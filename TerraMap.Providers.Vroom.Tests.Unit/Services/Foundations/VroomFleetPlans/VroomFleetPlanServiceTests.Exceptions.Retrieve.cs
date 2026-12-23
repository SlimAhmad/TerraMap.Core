// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;
using TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions;

namespace TerraMap.Providers.Vroom.Tests.Unit.Services.Foundations.VroomFleetPlans
{
    public partial class VroomFleetPlanServiceTests
    {
        [Theory]
        [InlineData(2)]
        [InlineData(4)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync(int code)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();

            var vroomPlanResponse = new VroomPlanResponse { Code = code, Error = GetRandomString() };

            var rejectedVroomFleetPlanException =
                new RejectedVroomFleetPlanException(
                    message: $"VROOM fleet plan request was rejected by the server: {vroomPlanResponse.Error}");

            var expectedVroomFleetPlanDependencyValidationException =
                new VroomFleetPlanDependencyValidationException(
                    message: "VROOM fleet plan dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: rejectedVroomFleetPlanException);

            this.vroomBrokerMock.Setup(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(vroomPlanResponse);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            VroomFleetPlanDependencyValidationException actualVroomFleetPlanDependencyValidationException =
                await Assert.ThrowsAsync<VroomFleetPlanDependencyValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualVroomFleetPlanDependencyValidationException.Should().BeEquivalentTo(
                expectedVroomFleetPlanDependencyValidationException);

            this.vroomBrokerMock.Verify(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVroomFleetPlanDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
