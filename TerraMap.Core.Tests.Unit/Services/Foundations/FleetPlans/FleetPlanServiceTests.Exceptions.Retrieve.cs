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
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.FleetPlans
{
    public partial class FleetPlanServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateRandomFleetPlanRequest();
            var providerException = new FakeFleetPlanProviderValidationException(GetRandomString());

            var rejectedFleetPlanException =
                new RejectedFleetPlanException(
                    message: "Fleet plan request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedFleetPlanDependencyValidationException =
                new FleetPlanDependencyValidationException(
                    message: "Fleet plan dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedFleetPlanException);

            SetupCapabilities(CreateFleetPlanCapabilities());

            this.fleetPlanBrokerMock.Setup(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanDependencyValidationException actualFleetPlanDependencyValidationException =
                await Assert.ThrowsAsync<FleetPlanDependencyValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanDependencyValidationException.Should().BeEquivalentTo(
                expectedFleetPlanDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanDependencyValidationException))),
                        Times.Once);

            this.fleetPlanBrokerMock.Verify(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
