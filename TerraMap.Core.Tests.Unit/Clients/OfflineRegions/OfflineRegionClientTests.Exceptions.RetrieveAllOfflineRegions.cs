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
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Models.Clients.OfflineRegions.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.OfflineRegions
{
    public partial class OfflineRegionClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveAllIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            var innerException = validationException.InnerException as Xeption;

            var expectedOfflineRegionClientValidationException =
                new OfflineRegionClientValidationException(
                    message: "Offline region client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionClient.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionClientValidationException actualOfflineRegionClientValidationException =
                await Assert.ThrowsAsync<OfflineRegionClientValidationException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionClientValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionClientValidationException);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
