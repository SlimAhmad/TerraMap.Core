// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            PlaceRequest somePlaceRequest = CreatePlaceRequest();

            var failedNominatimPlaceDependencyException =
                new FailedNominatimPlaceDependencyException(
                    message: "Failed Nominatim place dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedNominatimPlaceDependencyException =
                new NominatimPlaceDependencyException(
                    message: "Nominatim place dependency error occurred, contact support.",
                    innerException: failedNominatimPlaceDependencyException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.nominatimPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            NominatimPlaceDependencyException actualNominatimPlaceDependencyException =
                await Assert.ThrowsAsync<NominatimPlaceDependencyException>(
                    retrievePlacesTask.AsTask);

            // then
            actualNominatimPlaceDependencyException.Should().BeEquivalentTo(
                expectedNominatimPlaceDependencyException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedNominatimPlaceDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            PlaceRequest somePlaceRequest = CreatePlaceRequest();

            var failedNominatimPlaceDependencyException =
                new FailedNominatimPlaceDependencyException(
                    message: "Failed Nominatim place dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedNominatimPlaceDependencyException =
                new NominatimPlaceDependencyException(
                    message: "Nominatim place dependency error occurred, contact support.",
                    innerException: failedNominatimPlaceDependencyException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.nominatimPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            NominatimPlaceDependencyException actualNominatimPlaceDependencyException =
                await Assert.ThrowsAsync<NominatimPlaceDependencyException>(
                    retrievePlacesTask.AsTask);

            // then
            actualNominatimPlaceDependencyException.Should().BeEquivalentTo(
                expectedNominatimPlaceDependencyException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimPlaceDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreatePlaceRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutNominatimPlaceException =
                new TimeoutNominatimPlaceException(
                    message: "Failed Nominatim place timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedNominatimPlaceDependencyException =
                new NominatimPlaceDependencyException(
                    message: "Nominatim place dependency error occurred, contact support.",
                    innerException: timeoutNominatimPlaceException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.nominatimPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            NominatimPlaceDependencyException actualNominatimPlaceDependencyException =
                await Assert.ThrowsAsync<NominatimPlaceDependencyException>(
                    retrievePlacesTask.AsTask);

            // then
            actualNominatimPlaceDependencyException.Should().BeEquivalentTo(
                expectedNominatimPlaceDependencyException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimPlaceDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreatePlaceRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.nominatimPlaceService.RetrievePlacesAsync(somePlaceRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrievePlacesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreatePlaceRequest();
            var serviceException = new Exception(GetRandomString());

            var failedNominatimPlaceServiceException =
                new FailedNominatimPlaceServiceException(
                    message: "Failed Nominatim place service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedNominatimPlaceServiceException =
                new NominatimPlaceServiceException(
                    message: "Nominatim place service error occurred, contact support.",
                    innerException: failedNominatimPlaceServiceException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.nominatimPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            NominatimPlaceServiceException actualNominatimPlaceServiceException =
                await Assert.ThrowsAsync<NominatimPlaceServiceException>(
                    retrievePlacesTask.AsTask);

            // then
            actualNominatimPlaceServiceException.Should().BeEquivalentTo(
                expectedNominatimPlaceServiceException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimPlaceServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
