// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            PlaceRequest somePlaceRequest = CreatePlaceRequest();

            var failedMapboxPlaceDependencyException =
                new FailedMapboxPlaceDependencyException(
                    message: "Failed Mapbox place dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxPlaceDependencyException =
                new MapboxPlaceDependencyException(
                    message: "Mapbox place dependency error occurred, contact support.",
                    innerException: failedMapboxPlaceDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.mapboxPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceDependencyException actualMapboxPlaceDependencyException =
                await Assert.ThrowsAsync<MapboxPlaceDependencyException>(
                    retrievePlacesTask.AsTask);

            // then
            actualMapboxPlaceDependencyException.Should().BeEquivalentTo(
                expectedMapboxPlaceDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceDependencyException))),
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

            var failedMapboxPlaceDependencyException =
                new FailedMapboxPlaceDependencyException(
                    message: "Failed Mapbox place dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxPlaceDependencyException =
                new MapboxPlaceDependencyException(
                    message: "Mapbox place dependency error occurred, contact support.",
                    innerException: failedMapboxPlaceDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.mapboxPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceDependencyException actualMapboxPlaceDependencyException =
                await Assert.ThrowsAsync<MapboxPlaceDependencyException>(
                    retrievePlacesTask.AsTask);

            // then
            actualMapboxPlaceDependencyException.Should().BeEquivalentTo(
                expectedMapboxPlaceDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceDependencyException))),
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

            var timeoutMapboxPlaceException =
                new TimeoutMapboxPlaceException(
                    message: "Failed Mapbox place timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxPlaceDependencyException =
                new MapboxPlaceDependencyException(
                    message: "Mapbox place dependency error occurred, contact support.",
                    innerException: timeoutMapboxPlaceException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.mapboxPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceDependencyException actualMapboxPlaceDependencyException =
                await Assert.ThrowsAsync<MapboxPlaceDependencyException>(
                    retrievePlacesTask.AsTask);

            // then
            actualMapboxPlaceDependencyException.Should().BeEquivalentTo(
                expectedMapboxPlaceDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceDependencyException))),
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
                this.mapboxPlaceService.RetrievePlacesAsync(somePlaceRequest, cancelledToken);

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

            var failedMapboxPlaceServiceException =
                new FailedMapboxPlaceServiceException(
                    message: "Failed Mapbox place service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxPlaceServiceException =
                new MapboxPlaceServiceException(
                    message: "Mapbox place service error occurred, contact support.",
                    innerException: failedMapboxPlaceServiceException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.mapboxPlaceService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceServiceException actualMapboxPlaceServiceException =
                await Assert.ThrowsAsync<MapboxPlaceServiceException>(
                    retrievePlacesTask.AsTask);

            // then
            actualMapboxPlaceServiceException.Should().BeEquivalentTo(
                expectedMapboxPlaceServiceException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
