// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Orchestrations.OfflineRegions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.OfflineRegions
{
    public partial class OfflineRegionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnDownloadIfOfflineRegionIsNullAndLogItAsync()
        {
            // given
            OfflineRegion nullOfflineRegion = null;

            var nullOfflineRegionOrchestrationException =
                new NullOfflineRegionOrchestrationException(
                    message: "Offline region is null.");

            var expectedOfflineRegionOrchestrationValidationException =
                new OfflineRegionOrchestrationValidationException(
                    message: "Offline region orchestration validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: nullOfflineRegionOrchestrationException);

            // when
            ValueTask<OfflineRegion> offlineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    nullOfflineRegion,
                    progress: null,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationValidationException
                actualOfflineRegionOrchestrationValidationException =
                    await Assert.ThrowsAsync<OfflineRegionOrchestrationValidationException>(
                        offlineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnDownloadIfBoundsAreNullAndLogItAsync()
        {
            // given
            OfflineRegion invalidOfflineRegion = CreateRandomOfflineRegion();
            invalidOfflineRegion.Bounds = null;

            var invalidOfflineRegionOrchestrationException =
                new InvalidOfflineRegionOrchestrationException(
                    message: "Offline region is invalid, fix the errors and try again.");

            invalidOfflineRegionOrchestrationException.AddData(
                key: "Bounds",
                values: "Bounds are required");
            var expectedOfflineRegionOrchestrationValidationException =
                new OfflineRegionOrchestrationValidationException(
                    message: "Offline region orchestration validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: invalidOfflineRegionOrchestrationException);

            // when
            ValueTask<OfflineRegion> offlineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    invalidOfflineRegion,
                    progress: null,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationValidationException
                actualOfflineRegionOrchestrationValidationException =
                    await Assert.ThrowsAsync<OfflineRegionOrchestrationValidationException>(
                        offlineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-1, 5)]
        [InlineData(5, 31)]
        [InlineData(6, 5)]
        public async Task ShouldThrowValidationExceptionOnDownloadIfZoomLevelsAreInvalidAndLogItAsync(
            int minimumZoom, int maximumZoom)
        {
            // given
            OfflineRegion invalidOfflineRegion = CreateRandomOfflineRegion();
            invalidOfflineRegion.MinimumZoom = minimumZoom;
            invalidOfflineRegion.MaximumZoom = maximumZoom;

            var invalidOfflineRegionOrchestrationException =
                new InvalidOfflineRegionOrchestrationException(
                    message: "Offline region is invalid, fix the errors and try again.");

            invalidOfflineRegionOrchestrationException.AddData(
                key: "MinimumZoom",
                values: "Zoom levels must be between 0 and 30, with the minimum first");
            var expectedOfflineRegionOrchestrationValidationException =
                new OfflineRegionOrchestrationValidationException(
                    message: "Offline region orchestration validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: invalidOfflineRegionOrchestrationException);

            // when
            ValueTask<OfflineRegion> offlineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    invalidOfflineRegion,
                    progress: null,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationValidationException
                actualOfflineRegionOrchestrationValidationException =
                    await Assert.ThrowsAsync<OfflineRegionOrchestrationValidationException>(
                        offlineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false, true)]
        [InlineData(true, false)]
        public async Task ShouldThrowValidationExceptionOnDownloadIfDownloadIsNotAllowedAndLogItAsync(
            bool isPersistentCachingAllowed,
            bool isOfflineDownloadAllowed)
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();

            var tileCapabilities = new TileCapabilities
            {
                IsPersistentCachingAllowed = isPersistentCachingAllowed,
                IsOfflineDownloadAllowed = isOfflineDownloadAllowed
            };

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(tileCapabilities);

            var notSupportedOfflineRegionOrchestrationException =
                new NotSupportedOfflineRegionOrchestrationException(
                    message: "The tile provider does not allow offline downloads.");

            var expectedOfflineRegionOrchestrationValidationException =
                new OfflineRegionOrchestrationValidationException(
                    message: "Offline region orchestration validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: notSupportedOfflineRegionOrchestrationException);

            // when
            ValueTask<OfflineRegion> offlineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    someOfflineRegion,
                    progress: null,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationValidationException
                actualOfflineRegionOrchestrationValidationException =
                    await Assert.ThrowsAsync<OfflineRegionOrchestrationValidationException>(
                        offlineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationValidationException);

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnDownloadIfRegionHasTooManyTilesAndLogItAsync()
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            TileCoordinate tileCoordinate = CreateTileCoordinate(x: 1);

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateTileCapabilities());

            this.geometryBrokerMock.Setup(broker =>
                broker.GetTileCoordinatesAsync(someOfflineRegion.Bounds, someOfflineRegion.MinimumZoom))
                    .ReturnsAsync(Enumerable.Repeat(tileCoordinate, count: 1_000_001));

            var invalidOfflineRegionOrchestrationException =
                new InvalidOfflineRegionOrchestrationException(
                    message: "Offline region is invalid, fix the errors and try again.");

            invalidOfflineRegionOrchestrationException.AddData(
                key: "MaximumZoom",
                values: "Region has more than 1000000 tiles, use a smaller area or fewer zoom levels");
            var expectedOfflineRegionOrchestrationValidationException =
                new OfflineRegionOrchestrationValidationException(
                    message: "Offline region orchestration validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: invalidOfflineRegionOrchestrationException);

            // when
            ValueTask<OfflineRegion> offlineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    someOfflineRegion,
                    progress: null,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationValidationException
                actualOfflineRegionOrchestrationValidationException =
                    await Assert.ThrowsAsync<OfflineRegionOrchestrationValidationException>(
                        offlineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationValidationException);

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geometryBrokerMock.Verify(broker =>
                broker.GetTileCoordinatesAsync(someOfflineRegion.Bounds, someOfflineRegion.MinimumZoom),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
