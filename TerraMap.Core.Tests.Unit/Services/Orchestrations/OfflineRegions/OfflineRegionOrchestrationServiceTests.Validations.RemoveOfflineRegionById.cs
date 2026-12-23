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
        public async Task ShouldThrowValidationExceptionOnRemoveByIdIfOfflineRegionIsNotFoundAndLogItAsync()
        {
            // given
            Guid someOfflineRegionId = Guid.NewGuid();

            this.offlineRegionServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync([CreateRandomOfflineRegion()]);

            var notFoundOfflineRegionOrchestrationException =
                new NotFoundOfflineRegionOrchestrationException(
                    message: $"Could not find offline region with id: {someOfflineRegionId}.");

            var expectedOfflineRegionOrchestrationValidationException =
                new OfflineRegionOrchestrationValidationException(
                    message: "Offline region orchestration validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: notFoundOfflineRegionOrchestrationException);

            // when
            ValueTask<OfflineRegion> offlineRegionTask =
                this.offlineRegionOrchestrationService.RemoveOfflineRegionByIdAsync(
                    someOfflineRegionId,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationValidationException
                actualOfflineRegionOrchestrationValidationException =
                    await Assert.ThrowsAsync<OfflineRegionOrchestrationValidationException>(
                        offlineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationValidationException);

            this.offlineRegionServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
