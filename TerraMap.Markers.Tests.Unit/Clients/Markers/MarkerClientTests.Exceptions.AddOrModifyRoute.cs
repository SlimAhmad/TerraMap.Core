// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Clients.Markers.Exceptions;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Coordinations.Markers.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddOrModifyRouteIfValidationErrorOccursAsync()
        {
            // given
            var someMarkerRoute = new MarkerRoute();
            Xeption innerException = CreateInnerException();

            var validationException =
                new MarkerCoordinationDependencyValidationException(GetRandomString(), innerException);

            var expectedMarkerClientValidationException =
                new MarkerClientValidationException(
                    message: "Marker client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.markerCoordinationServiceMock.Setup(service =>
                service.AddOrModifyRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask actualTask =
                this.markerClient.AddOrModifyRouteAsync(someMarkerRoute, TestContext.Current.CancellationToken);

            MarkerClientValidationException actualMarkerClientValidationException =
                await Assert.ThrowsAsync<MarkerClientValidationException>(actualTask.AsTask);

            // then
            actualMarkerClientValidationException.Should().BeEquivalentTo(
                expectedMarkerClientValidationException);

            this.markerCoordinationServiceMock.Verify(service =>
                service.AddOrModifyRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnAddOrModifyRouteIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            var someMarkerRoute = new MarkerRoute();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedMarkerClientDependencyException =
                new MarkerClientDependencyException(
                    message: "Marker client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.markerCoordinationServiceMock.Setup(service =>
                service.AddOrModifyRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask actualTask =
                this.markerClient.AddOrModifyRouteAsync(someMarkerRoute, TestContext.Current.CancellationToken);

            MarkerClientDependencyException actualMarkerClientDependencyException =
                await Assert.ThrowsAsync<MarkerClientDependencyException>(actualTask.AsTask);

            // then
            actualMarkerClientDependencyException.Should().BeEquivalentTo(
                expectedMarkerClientDependencyException);

            this.markerCoordinationServiceMock.Verify(service =>
                service.AddOrModifyRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddOrModifyRouteIfServiceErrorOccursAsync()
        {
            // given
            var someMarkerRoute = new MarkerRoute();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedMarkerClientServiceException =
                new MarkerClientServiceException(
                    message: "Marker client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.markerCoordinationServiceMock.Setup(service =>
                service.AddOrModifyRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask actualTask =
                this.markerClient.AddOrModifyRouteAsync(someMarkerRoute, TestContext.Current.CancellationToken);

            MarkerClientServiceException actualMarkerClientServiceException =
                await Assert.ThrowsAsync<MarkerClientServiceException>(actualTask.AsTask);

            // then
            actualMarkerClientServiceException.Should().BeEquivalentTo(
                expectedMarkerClientServiceException);

            this.markerCoordinationServiceMock.Verify(service =>
                service.AddOrModifyRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddOrModifyRouteIfCanceledAsync()
        {
            // given
            var someMarkerRoute = new MarkerRoute();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask = this.markerClient.AddOrModifyRouteAsync(someMarkerRoute, canceledToken);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(actualTask.AsTask);
            this.markerCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
