// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Places
{
    public partial class PlaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreateRandomPlaceRequest();
            var providerException = new FakePlaceProviderValidationException(GetRandomString());

            var rejectedPlaceException =
                new RejectedPlaceException(
                    message: "Place request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedPlaceDependencyValidationException =
                new PlaceDependencyValidationException(
                    message: "Place dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedPlaceException);

            SetupCapabilities(CreatePlaceCapabilities());

            this.placeBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            PlaceDependencyValidationException actualPlaceDependencyValidationException =
                await Assert.ThrowsAsync<PlaceDependencyValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualPlaceDependencyValidationException.Should().BeEquivalentTo(
                expectedPlaceDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceDependencyValidationException))),
                        Times.Once);

            this.placeBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            PlaceRequest somePlaceRequest = CreateRandomPlaceRequest();

            var failedPlaceDependencyException =
                new FailedPlaceDependencyException(
                    message: "Failed place dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedPlaceDependencyException =
                new PlaceDependencyException(
                    message: "Place dependency error occurred, contact support.",
                    innerException: failedPlaceDependencyException);

            SetupCapabilities(CreatePlaceCapabilities());

            this.placeBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            PlaceDependencyException actualPlaceDependencyException =
                await Assert.ThrowsAsync<PlaceDependencyException>(
                    retrievePlacesTask.AsTask);

            // then
            actualPlaceDependencyException.Should().BeEquivalentTo(
                expectedPlaceDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceDependencyException))),
                        Times.Once);

            this.placeBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync(
            bool isInnerTokenCancelled)
        {
            // given
            PlaceRequest somePlaceRequest = CreateRandomPlaceRequest();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutPlaceException =
                new TimeoutPlaceException(
                    message: "Failed place timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedPlaceDependencyException =
                new PlaceDependencyException(
                    message: "Place dependency error occurred, contact support.",
                    innerException: timeoutPlaceException);

            SetupCapabilities(CreatePlaceCapabilities());

            this.placeBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            PlaceDependencyException actualPlaceDependencyException =
                await Assert.ThrowsAsync<PlaceDependencyException>(
                    retrievePlacesTask.AsTask);

            // then
            actualPlaceDependencyException.Should().BeEquivalentTo(
                expectedPlaceDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceDependencyException))),
                        Times.Once);

            this.placeBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreateRandomPlaceRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(somePlaceRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrievePlacesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreateRandomPlaceRequest();
            var serviceException = new Exception(GetRandomString());

            var failedPlaceServiceException =
                new FailedPlaceServiceException(
                    message: "Failed place service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedPlaceServiceException =
                new PlaceServiceException(
                    message: "Place service error occurred, contact support.",
                    innerException: failedPlaceServiceException);

            SetupCapabilities(CreatePlaceCapabilities());

            this.placeBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            PlaceServiceException actualPlaceServiceException =
                await Assert.ThrowsAsync<PlaceServiceException>(
                    retrievePlacesTask.AsTask);

            // then
            actualPlaceServiceException.Should().BeEquivalentTo(
                expectedPlaceServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceServiceException))),
                        Times.Once);

            this.placeBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
