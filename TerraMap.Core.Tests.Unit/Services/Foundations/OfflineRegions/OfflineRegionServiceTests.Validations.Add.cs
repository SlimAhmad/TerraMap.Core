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
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OfflineRegions
{
    public partial class OfflineRegionServiceTests
    {
        public static TheoryData<OfflineRegion, string, string> InvalidOfflineRegions()
        {
            const string zoomMessage = "Zoom levels must be between 0 and 30, with the minimum first";

            const string boundsMessage =
                "Latitudes must be between -90 and 90 with south below north, " +
                    "and longitudes between -180 and 180";

            var invalidOfflineRegions = new TheoryData<OfflineRegion, string, string>
            {
                { CreateOfflineRegion(region => region.Id = Guid.Empty), "Id", "Id is required" },
                { CreateOfflineRegion(region => region.Name = null), "Name", "Text is required" },
                { CreateOfflineRegion(region => region.Name = " "), "Name", "Text is required" },
                { CreateOfflineRegion(region => region.MinimumZoom = -1), "MinimumZoom", zoomMessage },
                { CreateOfflineRegion(region => region.MaximumZoom = 31), "MinimumZoom", zoomMessage },
                { CreateOfflineRegion(region => region.MinimumZoom = 13), "MinimumZoom", zoomMessage },
                { CreateOfflineRegion(region => region.Bounds = null), "Bounds", boundsMessage },
                { CreateOfflineRegion(region => region.Bounds.North = 90.1), "Bounds", boundsMessage },
                { CreateOfflineRegion(region => region.Bounds.South = 6.9), "Bounds", boundsMessage },
                { CreateOfflineRegion(region => region.Bounds.West = -180.1), "Bounds", boundsMessage },
                { CreateOfflineRegion(region => region.Bounds.East = double.NaN), "Bounds", boundsMessage }
            };

            return invalidOfflineRegions;
        }

        private static OfflineRegion CreateOfflineRegion(Action<OfflineRegion> change)
        {
            OfflineRegion offlineRegion = CreateRandomOfflineRegion();
            change(offlineRegion);

            return offlineRegion;
        }

        [Theory]
        [MemberData(nameof(InvalidOfflineRegions))]
        public async Task ShouldThrowValidationExceptionOnAddIfOfflineRegionIsInvalidAndLogItAsync(
            OfflineRegion invalidOfflineRegion,
            string invalidParameter,
            string expectedMessage)
        {
            // given

            var invalidOfflineRegionException =
                new InvalidOfflineRegionException(
                    message: "Offline region is invalid, fix the errors and try again.");

            invalidOfflineRegionException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedOfflineRegionValidationException =
                new OfflineRegionValidationException(
                    message: "Offline region validation error occurred, fix the errors and try again.",
                    innerException: invalidOfflineRegionException);

            // when
            ValueTask<OfflineRegion> addOfflineRegionTask =
                this.offlineRegionService.AddOfflineRegionAsync(
                    invalidOfflineRegion,
                    TestContext.Current.CancellationToken);

            OfflineRegionValidationException actualOfflineRegionValidationException =
                await Assert.ThrowsAsync<OfflineRegionValidationException>(
                    addOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfOfflineRegionIsNullAndLogItAsync()
        {
            // given
            OfflineRegion nullOfflineRegion = null;

            var nullOfflineRegionException =
                new NullOfflineRegionException(
                    message: "Offline region is null.");

            var expectedOfflineRegionValidationException =
                new OfflineRegionValidationException(
                    message: "Offline region validation error occurred, fix the errors and try again.",
                    innerException: nullOfflineRegionException);

            // when
            ValueTask<OfflineRegion> addOfflineRegionTask =
                this.offlineRegionService.AddOfflineRegionAsync(
                    nullOfflineRegion,
                    TestContext.Current.CancellationToken);

            OfflineRegionValidationException actualOfflineRegionValidationException =
                await Assert.ThrowsAsync<OfflineRegionValidationException>(
                    addOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfStorageIsNotSupportedAndLogItAsync()
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            var notSupportedException = new NotSupportedException(GetRandomString());

            var notSupportedOfflineRegionException =
                new NotSupportedOfflineRegionException(
                    message: "Offline regions are not supported, set a tile provider and a tile storage file.",
                    innerException: notSupportedException,
                    data: notSupportedException.Data);

            var expectedOfflineRegionValidationException =
                new OfflineRegionValidationException(
                    message: "Offline region validation error occurred, fix the errors and try again.",
                    innerException: notSupportedOfflineRegionException);

            this.offlineRegionStorageBrokerMock.Setup(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(
                    It.IsAny<OfflineRegion>(),
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(notSupportedException);

            // when
            ValueTask<OfflineRegion> addOfflineRegionTask =
                this.offlineRegionService.AddOfflineRegionAsync(
                    someOfflineRegion,
                    TestContext.Current.CancellationToken);

            OfflineRegionValidationException actualOfflineRegionValidationException =
                await Assert.ThrowsAsync<OfflineRegionValidationException>(
                    addOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionValidationException);

            this.offlineRegionStorageBrokerMock.Verify(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(
                    It.IsAny<OfflineRegion>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
