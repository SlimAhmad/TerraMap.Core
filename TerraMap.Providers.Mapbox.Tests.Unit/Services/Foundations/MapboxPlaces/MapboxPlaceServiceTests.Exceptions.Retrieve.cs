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
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreatePlaceRequest();

            var mapboxFeatureResponse = new MapboxFeatureResponse();
            mapboxFeatureResponse.Message = GetRandomString();

            var rejectedMapboxPlaceException =
                new RejectedMapboxPlaceException(
                    message: "Mapbox place request was rejected by the server: " +
                        mapboxFeatureResponse.Message);

            var expectedMapboxPlaceDependencyValidationException =
                new MapboxPlaceDependencyValidationException(
                    message: "Mapbox place dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMapboxPlaceException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxFeatureResponse);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.mapboxPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceDependencyValidationException actualMapboxPlaceDependencyValidationException =
                await Assert.ThrowsAsync<MapboxPlaceDependencyValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualMapboxPlaceDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxPlaceDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
