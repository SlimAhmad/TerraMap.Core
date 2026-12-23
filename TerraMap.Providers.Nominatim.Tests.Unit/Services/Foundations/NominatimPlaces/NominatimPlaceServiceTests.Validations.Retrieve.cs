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
        public static TheoryData<PlaceRequest, string, string> InvalidRequests()
        {
            var bounds = new CoordinateBounds { West = 179, East = -179 };

            return new TheoryData<PlaceRequest, string, string>
            {
                {
                    new PlaceRequest(),
                    nameof(PlaceRequest.Query),
                    "Text is required"
                },
                {
                    new PlaceRequest { Query = "Suva", Bounds = bounds },
                    nameof(PlaceRequest.Bounds),
                    "Nominatim can't search an area that crosses the 180th meridian"
                }
            };
        }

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

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            PlaceRequest invalidPlaceRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidNominatimPlaceRequestException =
                new InvalidNominatimPlaceRequestException(
                    message: "Nominatim place request is invalid, fix the errors and try again.");

            invalidNominatimPlaceRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedNominatimPlaceValidationException =
                new NominatimPlaceValidationException(
                    message: "Nominatim place validation error occurred, fix the errors and try again.",
                    innerException: invalidNominatimPlaceRequestException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.nominatimPlaceService.RetrievePlacesAsync(
                    invalidPlaceRequest,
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
