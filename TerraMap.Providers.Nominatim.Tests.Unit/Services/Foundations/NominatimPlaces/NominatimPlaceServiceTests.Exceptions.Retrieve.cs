// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Net;
using System.Net.Http;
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
        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.UnprocessableEntity)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync(
            HttpStatusCode statusCode)
        {
            // given
            PlaceRequest somePlaceRequest = CreatePlaceRequest();
            HttpRequestException httpRequestException = CreateHttpRequestException(statusCode);

            var rejectedNominatimPlaceException =
                new RejectedNominatimPlaceException(
                    message: "Nominatim place request was rejected by the server, fix the errors and try again.",
                    innerException: httpRequestException,
                    data: httpRequestException.Data);

            var expectedNominatimPlaceDependencyValidationException =
                new NominatimPlaceDependencyValidationException(
                    message: "Nominatim place dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedNominatimPlaceException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(httpRequestException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.nominatimPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            NominatimPlaceDependencyValidationException actualNominatimPlaceDependencyValidationException =
                await Assert.ThrowsAsync<NominatimPlaceDependencyValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualNominatimPlaceDependencyValidationException.Should().BeEquivalentTo(
                expectedNominatimPlaceDependencyValidationException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimPlaceDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
