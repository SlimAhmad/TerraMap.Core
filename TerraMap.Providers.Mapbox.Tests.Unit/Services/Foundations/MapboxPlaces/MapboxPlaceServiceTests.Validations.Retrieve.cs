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
    }
}
