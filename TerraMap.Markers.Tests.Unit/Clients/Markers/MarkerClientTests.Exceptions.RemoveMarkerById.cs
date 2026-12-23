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
using TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRemoveIfValidationErrorOccursAsync()
        {
            // given
            string someId = GetRandomString();
            Xeption innerException = CreateInnerException();

            var validationException =
                new MarkerOrchestrationDependencyValidationException(GetRandomString(), innerException);

            var expectedMarkerClientValidationException =
                new MarkerClientValidationException(
                    message: "Marker client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.RemoveMarkerByIdAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask actualTask =
                this.markerClient.RemoveMarkerByIdAsync(someId, TestContext.Current.CancellationToken);

            MarkerClientValidationException actualMarkerClientValidationException =
                await Assert.ThrowsAsync<MarkerClientValidationException>(actualTask.AsTask);

            // then
            actualMarkerClientValidationException.Should().BeEquivalentTo(
                expectedMarkerClientValidationException);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.RemoveMarkerByIdAsync(someId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRemoveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            string someId = GetRandomString();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedMarkerClientDependencyException =
                new MarkerClientDependencyException(
                    message: "Marker client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.RemoveMarkerByIdAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask actualTask =
                this.markerClient.RemoveMarkerByIdAsync(someId, TestContext.Current.CancellationToken);

            MarkerClientDependencyException actualMarkerClientDependencyException =
                await Assert.ThrowsAsync<MarkerClientDependencyException>(actualTask.AsTask);

            // then
            actualMarkerClientDependencyException.Should().BeEquivalentTo(
                expectedMarkerClientDependencyException);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.RemoveMarkerByIdAsync(someId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveIfServiceErrorOccursAsync()
        {
            // given
            string someId = GetRandomString();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedMarkerClientServiceException =
                new MarkerClientServiceException(
                    message: "Marker client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.RemoveMarkerByIdAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask actualTask =
                this.markerClient.RemoveMarkerByIdAsync(someId, TestContext.Current.CancellationToken);

            MarkerClientServiceException actualMarkerClientServiceException =
                await Assert.ThrowsAsync<MarkerClientServiceException>(actualTask.AsTask);

            // then
            actualMarkerClientServiceException.Should().BeEquivalentTo(
                expectedMarkerClientServiceException);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.RemoveMarkerByIdAsync(someId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRemoveIfCanceledAsync()
        {
            // given
            string someId = GetRandomString();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask = this.markerClient.RemoveMarkerByIdAsync(someId, canceledToken);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(actualTask.AsTask);
            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
