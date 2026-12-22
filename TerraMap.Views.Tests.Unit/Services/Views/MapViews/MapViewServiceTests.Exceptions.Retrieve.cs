// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Views.Models.Views.MapViews;
using TerraMap.Views.Models.Views.MapViews.Exceptions;
using Xeptions;

namespace TerraMap.Views.Tests.Unit.Services.Views.MapViews
{
    public partial class MapViewServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            string someMapSourceId = GetRandomString();

            var expectedMapViewDependencyException =
                new MapViewDependencyException(
                    message: "Map view dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.capabilityClientMock.Setup(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<MapView> retrieveMapViewTask =
                this.mapViewService.RetrieveMapViewAsync(
                    someMapSourceId,
                    TestContext.Current.CancellationToken);

            MapViewDependencyException actualMapViewDependencyException =
                await Assert.ThrowsAsync<MapViewDependencyException>(
                    retrieveMapViewTask.AsTask);

            // then
            actualMapViewDependencyException.Should().BeEquivalentTo(
                expectedMapViewDependencyException);

            this.capabilityClientMock.Verify(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapViewDependencyException))),
                        Times.Once);

            this.capabilityClientMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someMapSourceId = GetRandomString();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutMapViewException =
                new TimeoutMapViewException(
                    message: "Failed map view timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapViewDependencyException =
                new MapViewDependencyException(
                    message: "Map view dependency error occurred, contact support.",
                    innerException: timeoutMapViewException);

            this.capabilityClientMock.Setup(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<MapView> retrieveMapViewTask =
                this.mapViewService.RetrieveMapViewAsync(
                    someMapSourceId,
                    TestContext.Current.CancellationToken);

            MapViewDependencyException actualMapViewDependencyException =
                await Assert.ThrowsAsync<MapViewDependencyException>(
                    retrieveMapViewTask.AsTask);

            // then
            actualMapViewDependencyException.Should().BeEquivalentTo(
                expectedMapViewDependencyException);

            this.capabilityClientMock.Verify(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapViewDependencyException))),
                        Times.Once);

            this.capabilityClientMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            string someMapSourceId = GetRandomString();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<MapView> retrieveMapViewTask =
                this.mapViewService.RetrieveMapViewAsync(someMapSourceId, cancelledToken);

            // then
            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveMapViewTask.AsTask);

            actualException.CancellationToken.Should().Be(cancelledToken);
            this.capabilityClientMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
