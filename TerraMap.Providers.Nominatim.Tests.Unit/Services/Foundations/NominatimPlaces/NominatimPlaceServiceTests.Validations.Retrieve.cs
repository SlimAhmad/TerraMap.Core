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
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimPlaces.Exceptions;

namespace TerraMap.Providers.Nominatim.Tests.Unit.Services.Foundations.NominatimPlaces
{
    public partial class NominatimPlaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            PlaceRequest nullPlaceRequest = null;

            var nullNominatimPlaceRequestException =
                new NullNominatimPlaceRequestException(
                    message: "Nominatim place request is null.");

            var expectedNominatimPlaceValidationException =
                new NominatimPlaceValidationException(
                    message: "Nominatim place validation error occurred, fix the errors and try again.",
                    innerException: nullNominatimPlaceRequestException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.nominatimPlaceService.RetrievePlacesAsync(
                    nullPlaceRequest,
                    TestContext.Current.CancellationToken);

            NominatimPlaceValidationException actualNominatimPlaceValidationException =
                await Assert.ThrowsAsync<NominatimPlaceValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualNominatimPlaceValidationException.Should().BeEquivalentTo(
                expectedNominatimPlaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimPlaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
