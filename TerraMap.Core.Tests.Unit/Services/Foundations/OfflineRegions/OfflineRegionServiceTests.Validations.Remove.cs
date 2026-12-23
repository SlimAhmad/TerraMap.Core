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
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRemoveIfOfflineRegionIsNullAndLogItAsync()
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
            ValueTask<OfflineRegion> removeOfflineRegionTask =
                this.offlineRegionService.RemoveOfflineRegionAsync(
                    nullOfflineRegion,
                    TestContext.Current.CancellationToken);

            OfflineRegionValidationException actualOfflineRegionValidationException =
                await Assert.ThrowsAsync<OfflineRegionValidationException>(
                    removeOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
