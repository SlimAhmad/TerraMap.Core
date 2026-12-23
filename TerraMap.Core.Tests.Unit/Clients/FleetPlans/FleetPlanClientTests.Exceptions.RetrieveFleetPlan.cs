// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Models.Clients.FleetPlans.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.FleetPlans
{
    public partial class FleetPlanClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = new Filler<FleetPlanRequest>().WithDates().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedFleetPlanClientValidationException =
                new FleetPlanClientValidationException(
                    message: "Fleet plan client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.fleetPlanServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanClient.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanClientValidationException actualFleetPlanClientValidationException =
                await Assert.ThrowsAsync<FleetPlanClientValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanClientValidationException.Should().BeEquivalentTo(
                expectedFleetPlanClientValidationException);

            this.fleetPlanServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.fleetPlanServiceMock.VerifyNoOtherCalls();
        }
    }
}
