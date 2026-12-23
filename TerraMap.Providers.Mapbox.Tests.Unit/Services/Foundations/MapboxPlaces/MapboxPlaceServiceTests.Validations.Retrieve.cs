// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaces.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaces
{
    public partial class MapboxPlaceServiceTests
    {
        public static TheoryData<PlaceRequest, string, string> InvalidRequests()
        {
            var bounds = new CoordinateBounds { West = 179, East = -179 };

            return new TheoryData<PlaceRequest, string, string>
            {
                { new PlaceRequest(), nameof(PlaceRequest.Query), "Text is required" },
                {
                    new PlaceRequest { Query = "Suva", Bounds = bounds },
                    nameof(PlaceRequest.Bounds),
                    "Mapbox can't search an area that crosses the 180th meridian"
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            PlaceRequest nullPlaceRequest = null;

            var nullMapboxPlaceRequestException =
                new NullMapboxPlaceRequestException(
                    message: "Mapbox place request is null.");

            var expectedMapboxPlaceValidationException =
                new MapboxPlaceValidationException(
                    message: "Mapbox place validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxPlaceRequestException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.mapboxPlaceService.RetrievePlacesAsync(
                    nullPlaceRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceValidationException actualMapboxPlaceValidationException =
                await Assert.ThrowsAsync<MapboxPlaceValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualMapboxPlaceValidationException.Should().BeEquivalentTo(
                expectedMapboxPlaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            PlaceRequest invalidPlaceRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidMapboxPlaceRequestException =
                new InvalidMapboxPlaceRequestException(
                    message: "Mapbox place request is invalid, fix the errors and try again.");

            invalidMapboxPlaceRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedMapboxPlaceValidationException =
                new MapboxPlaceValidationException(
                    message: "Mapbox place validation error occurred, fix the errors and try again.",
                    innerException: invalidMapboxPlaceRequestException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.mapboxPlaceService.RetrievePlacesAsync(
                    invalidPlaceRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceValidationException actualMapboxPlaceValidationException =
                await Assert.ThrowsAsync<MapboxPlaceValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualMapboxPlaceValidationException.Should().BeEquivalentTo(
                expectedMapboxPlaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
