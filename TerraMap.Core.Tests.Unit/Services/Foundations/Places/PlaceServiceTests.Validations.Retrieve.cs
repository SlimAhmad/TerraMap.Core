// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Places
{
    public partial class PlaceServiceTests
    {
        public static TheoryData<PlaceRequest, string, string> InvalidPlaceRequests()
        {
            const string worldMessage =
                "Latitude must be between -90 and 90, and longitude between -180 and 180";

            const string boundsMessage =
                "Latitudes must be between -90 and 90 with south below north, " +
                    "and longitudes between -180 and 180";

            var invalidPlaceRequests = new TheoryData<PlaceRequest, string, string>
            {
                { new PlaceRequest(), nameof(PlaceRequest.Query), "Text is required" },
                { new PlaceRequest { Query = " " }, nameof(PlaceRequest.Query), "Text is required" },
                {
                    new PlaceRequest { Query = "Bakery", MaximumResultCount = 0 },
                    nameof(PlaceRequest.MaximumResultCount),
                    "Value must be at least 1"
                }
            };

            foreach ((double latitude, double longitude) in new[]
            {
                (-90.1, 0.0), (90.1, 0.0), (double.NaN, 0.0), (0.0, -180.1), (0.0, 180.1), (0.0, double.NaN)
            })
            {
                var coordinate = new Coordinate { Latitude = latitude, Longitude = longitude };

                invalidPlaceRequests.Add(
                    new PlaceRequest { Query = "Bakery", Center = coordinate },
                    nameof(PlaceRequest.Center),
                    worldMessage);
            }

            foreach (CoordinateBounds bounds in new[]
            {
                CreateBounds(south: -90.1, west: 0, north: 0, east: 0),
                CreateBounds(south: 0, west: -180.1, north: 0, east: 0),
                CreateBounds(south: 0, west: 0, north: 90.1, east: 0),
                CreateBounds(south: 0, west: 0, north: 0, east: 180.1),
                CreateBounds(south: 1, west: 0, north: 0, east: 0),
                CreateBounds(south: double.NaN, west: 0, north: 0, east: 0)
            })
            {
                invalidPlaceRequests.Add(
                    new PlaceRequest { Query = "Bakery", Bounds = bounds },
                    nameof(PlaceRequest.Bounds),
                    boundsMessage);
            }

            return invalidPlaceRequests;
        }

        public static TheoryData<PlaceRequest, PlaceCapabilities, string> UnsupportedPlaceRequests()
        {
            PlaceRequest placeRequest = CreateRandomPlaceRequest();
            PlaceRequest centerPlaceRequest = CreateRandomPlaceRequest();
            centerPlaceRequest.Center = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            PlaceRequest boundsPlaceRequest = CreateRandomPlaceRequest();
            boundsPlaceRequest.Bounds = CreateBounds(south: 6, west: 3, north: 7, east: 4);
            PlaceRequest largePlaceRequest = CreateRandomPlaceRequest();
            largePlaceRequest.MaximumResultCount = 41;

            return new TheoryData<PlaceRequest, PlaceCapabilities, string>
            {
                {
                    placeRequest,
                    null,
                    "Places are not supported, no place provider is registered."
                },
                {
                    centerPlaceRequest,
                    CreatePlaceCapabilities(),
                    "Places around a coordinate are not supported by the provider."
                },
                {
                    boundsPlaceRequest,
                    CreatePlaceCapabilities(),
                    "Places in an area are not supported by the provider."
                },
                {
                    largePlaceRequest,
                    CreatePlaceCapabilities(),
                    "41 results are not supported, the provider supports up to 40."
                }
            };
        }

        private static CoordinateBounds CreateBounds(double south, double west, double north, double east)
        {
            return new CoordinateBounds
            {
                South = south,
                West = west,
                North = north,
                East = east
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfPlaceRequestIsNullAndLogItAsync()
        {
            // given
            PlaceRequest nullPlaceRequest = null;

            var nullPlaceRequestException =
                new NullPlaceRequestException(
                    message: "Place request is null.");

            var expectedPlaceValidationException =
                new PlaceValidationException(
                    message: "Place validation error occurred, fix the errors and try again.",
                    innerException: nullPlaceRequestException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(
                    nullPlaceRequest,
                    TestContext.Current.CancellationToken);

            PlaceValidationException actualPlaceValidationException =
                await Assert.ThrowsAsync<PlaceValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualPlaceValidationException.Should().BeEquivalentTo(
                expectedPlaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidPlaceRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfPlaceRequestIsInvalidAndLogItAsync(
            PlaceRequest invalidPlaceRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidPlaceRequestException =
                new InvalidPlaceRequestException(
                    message: "Place request is invalid, fix the errors and try again.");

            invalidPlaceRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedPlaceValidationException =
                new PlaceValidationException(
                    message: "Place validation error occurred, fix the errors and try again.",
                    innerException: invalidPlaceRequestException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(
                    invalidPlaceRequest,
                    TestContext.Current.CancellationToken);

            PlaceValidationException actualPlaceValidationException =
                await Assert.ThrowsAsync<PlaceValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualPlaceValidationException.Should().BeEquivalentTo(
                expectedPlaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(UnsupportedPlaceRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfPlaceRequestIsNotSupportedAndLogItAsync(
            PlaceRequest unsupportedPlaceRequest,
            PlaceCapabilities placeCapabilities,
            string expectedMessage)
        {
            // given
            var notSupportedPlaceException =
                new NotSupportedPlaceException(
                    message: expectedMessage);

            var expectedPlaceValidationException =
                new PlaceValidationException(
                    message: "Place validation error occurred, fix the errors and try again.",
                    innerException: notSupportedPlaceException);

            SetupCapabilities(placeCapabilities);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(
                    unsupportedPlaceRequest,
                    TestContext.Current.CancellationToken);

            PlaceValidationException actualPlaceValidationException =
                await Assert.ThrowsAsync<PlaceValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualPlaceValidationException.Should().BeEquivalentTo(
                expectedPlaceValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
