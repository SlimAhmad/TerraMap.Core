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
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.PlaceSuggestions
{
    public partial class PlaceSuggestionServiceTests
    {
        public static TheoryData<PlaceSuggestionRequest, string, string> InvalidPlaceSuggestionRequests()
        {
            const string worldMessage =
                "Latitude must be between -90 and 90, and longitude between -180 and 180";

            const string boundsMessage =
                "Latitudes must be between -90 and 90 with south below north, " +
                    "and longitudes between -180 and 180";

            var invalidPlaceSuggestionRequests = new TheoryData<PlaceSuggestionRequest, string, string>
            {
                { new PlaceSuggestionRequest(), nameof(PlaceSuggestionRequest.Query), "Text is required" },
                {
                    new PlaceSuggestionRequest { Query = " " },
                    nameof(PlaceSuggestionRequest.Query),
                    "Text is required"
                },
                {
                    new PlaceSuggestionRequest { Query = "Bakery", MaximumResultCount = 0 },
                    nameof(PlaceSuggestionRequest.MaximumResultCount),
                    "Value must be at least 1"
                }
            };

            foreach ((double latitude, double longitude) in new[]
            {
                (-90.1, 0.0), (90.1, 0.0), (double.NaN, 0.0), (0.0, -180.1), (0.0, 180.1), (0.0, double.NaN)
            })
            {
                var coordinate = new Coordinate { Latitude = latitude, Longitude = longitude };

                invalidPlaceSuggestionRequests.Add(
                    new PlaceSuggestionRequest { Query = "Bakery", Center = coordinate },
                    nameof(PlaceSuggestionRequest.Center),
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
                invalidPlaceSuggestionRequests.Add(
                    new PlaceSuggestionRequest { Query = "Bakery", Bounds = bounds },
                    nameof(PlaceSuggestionRequest.Bounds),
                    boundsMessage);
            }

            return invalidPlaceSuggestionRequests;
        }

        public static TheoryData<PlaceSuggestionRequest, PlaceSuggestionCapabilities, string>
            UnsupportedPlaceSuggestionRequests()
        {
            PlaceSuggestionRequest placeSuggestionRequest = CreateRandomPlaceSuggestionRequest();
            PlaceSuggestionRequest centerPlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();
            centerPlaceSuggestionRequest.Center = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            PlaceSuggestionRequest boundsPlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();
            boundsPlaceSuggestionRequest.Bounds = CreateBounds(south: 6, west: 3, north: 7, east: 4);
            PlaceSuggestionRequest largePlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();
            largePlaceSuggestionRequest.MaximumResultCount = 41;

            return new TheoryData<PlaceSuggestionRequest, PlaceSuggestionCapabilities, string>
            {
                {
                    placeSuggestionRequest,
                    null,
                    "Place suggestions are not supported, no place suggestion provider is registered."
                },
                {
                    centerPlaceSuggestionRequest,
                    CreatePlaceSuggestionCapabilities(),
                    "Place suggestions around a coordinate are not supported by the provider."
                },
                {
                    boundsPlaceSuggestionRequest,
                    CreatePlaceSuggestionCapabilities(),
                    "Place suggestions in an area are not supported by the provider."
                },
                {
                    largePlaceSuggestionRequest,
                    CreatePlaceSuggestionCapabilities(),
                    "41 suggestions are not supported, the provider supports up to 40."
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
        public async Task ShouldThrowValidationExceptionOnRetrieveIfPlaceSuggestionRequestIsNullAndLogItAsync()
        {
            // given
            PlaceSuggestionRequest nullPlaceSuggestionRequest = null;

            var nullPlaceSuggestionRequestException =
                new NullPlaceSuggestionRequestException(
                    message: "Place suggestion request is null.");

            var expectedPlaceSuggestionValidationException =
                new PlaceSuggestionValidationException(
                    message: "Place suggestion validation error occurred, fix the errors and try again.",
                    innerException: nullPlaceSuggestionRequestException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.placeSuggestionService.RetrievePlaceSuggestionsAsync(
                    nullPlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionValidationException actualPlaceSuggestionValidationException =
                await Assert.ThrowsAsync<PlaceSuggestionValidationException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualPlaceSuggestionValidationException.Should().BeEquivalentTo(
                expectedPlaceSuggestionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidPlaceSuggestionRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfPlaceSuggestionRequestIsInvalidAndLogItAsync(
            PlaceSuggestionRequest invalidPlaceSuggestionRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidPlaceSuggestionRequestException =
                new InvalidPlaceSuggestionRequestException(
                    message: "Place suggestion request is invalid, fix the errors and try again.");

            invalidPlaceSuggestionRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedPlaceSuggestionValidationException =
                new PlaceSuggestionValidationException(
                    message: "Place suggestion validation error occurred, fix the errors and try again.",
                    innerException: invalidPlaceSuggestionRequestException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.placeSuggestionService.RetrievePlaceSuggestionsAsync(
                    invalidPlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionValidationException actualPlaceSuggestionValidationException =
                await Assert.ThrowsAsync<PlaceSuggestionValidationException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualPlaceSuggestionValidationException.Should().BeEquivalentTo(
                expectedPlaceSuggestionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(UnsupportedPlaceSuggestionRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfPlaceSuggestionRequestIsNotSupportedAndLogItAsync(
            PlaceSuggestionRequest unsupportedPlaceSuggestionRequest,
            PlaceSuggestionCapabilities placeSuggestionCapabilities,
            string expectedMessage)
        {
            // given
            var notSupportedPlaceSuggestionException =
                new NotSupportedPlaceSuggestionException(
                    message: expectedMessage);

            var expectedPlaceSuggestionValidationException =
                new PlaceSuggestionValidationException(
                    message: "Place suggestion validation error occurred, fix the errors and try again.",
                    innerException: notSupportedPlaceSuggestionException);

            SetupCapabilities(placeSuggestionCapabilities);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.placeSuggestionService.RetrievePlaceSuggestionsAsync(
                    unsupportedPlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionValidationException actualPlaceSuggestionValidationException =
                await Assert.ThrowsAsync<PlaceSuggestionValidationException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualPlaceSuggestionValidationException.Should().BeEquivalentTo(
                expectedPlaceSuggestionValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
