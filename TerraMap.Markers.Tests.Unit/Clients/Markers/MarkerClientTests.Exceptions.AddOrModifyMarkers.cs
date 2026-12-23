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
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Clients.Markers.Exceptions;
using TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddOrModifyIfValidationErrorOccursAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = CreateRandomMarkers();
            Xeption innerException = CreateInnerException();

            var validationException =
                new MarkerOrchestrationDependencyValidationException(GetRandomString(), innerException);

            var expectedMarkerClientValidationException =
                new MarkerClientValidationException(
                    message: "Marker client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.AddOrModifyMarkersAsync(someMarkers, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask actualTask =
                this.markerClient.AddOrModifyMarkersAsync(someMarkers, TestContext.Current.CancellationToken);

            MarkerClientValidationException actualMarkerClientValidationException =
                await Assert.ThrowsAsync<MarkerClientValidationException>(actualTask.AsTask);

            // then
            actualMarkerClientValidationException.Should().BeEquivalentTo(
                expectedMarkerClientValidationException);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.AddOrModifyMarkersAsync(someMarkers, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnAddOrModifyIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            List<MarkerAnnotation> someMarkers = CreateRandomMarkers();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedMarkerClientDependencyException =
                new MarkerClientDependencyException(
                    message: "Marker client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.AddOrModifyMarkersAsync(someMarkers, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask actualTask =
                this.markerClient.AddOrModifyMarkersAsync(someMarkers, TestContext.Current.CancellationToken);

            MarkerClientDependencyException actualMarkerClientDependencyException =
                await Assert.ThrowsAsync<MarkerClientDependencyException>(actualTask.AsTask);

            // then
            actualMarkerClientDependencyException.Should().BeEquivalentTo(
                expectedMarkerClientDependencyException);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.AddOrModifyMarkersAsync(someMarkers, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddOrModifyIfServiceErrorOccursAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = CreateRandomMarkers();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedMarkerClientServiceException =
                new MarkerClientServiceException(
                    message: "Marker client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.AddOrModifyMarkersAsync(someMarkers, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask actualTask =
                this.markerClient.AddOrModifyMarkersAsync(someMarkers, TestContext.Current.CancellationToken);

            MarkerClientServiceException actualMarkerClientServiceException =
                await Assert.ThrowsAsync<MarkerClientServiceException>(actualTask.AsTask);

            // then
            actualMarkerClientServiceException.Should().BeEquivalentTo(
                expectedMarkerClientServiceException);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.AddOrModifyMarkersAsync(someMarkers, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddOrModifyIfCanceledAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = CreateRandomMarkers();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask = this.markerClient.AddOrModifyMarkersAsync(someMarkers, canceledToken);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(actualTask.AsTask);
            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
