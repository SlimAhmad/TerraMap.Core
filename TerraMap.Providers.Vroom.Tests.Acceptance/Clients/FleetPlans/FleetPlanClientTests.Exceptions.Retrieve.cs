// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Models.Clients.FleetPlans.Exceptions;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;

namespace TerraMap.Providers.Vroom.Tests.Acceptance.Clients.FleetPlans
{
    public sealed partial class FleetPlanClientTests
    {
        [Theory]
        [InlineData(HttpStatusCode.BadRequest, 2)]
        [InlineData(HttpStatusCode.RequestEntityTooLarge, 4)]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfServerRejectsAsync(
            HttpStatusCode statusCode,
            int code)
        {
            // given
            SetupResponse(statusCode, $"{{ \"code\": {code}, \"error\": \"Some reason\" }}");

            // when
            ValueTask<FleetPlan> retrieveTask =
                this.terraMapClient.FleetPlanClient.RetrieveFleetPlanAsync(
                    CreateFleetPlanRequest(),
                    TestContext.Current.CancellationToken);

            FleetPlanClientValidationException actualException =
                await Assert.ThrowsAsync<FleetPlanClientValidationException>(retrieveTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<RejectedFleetPlanException>();
        }

        [Theory]
        [InlineData(HttpStatusCode.Forbidden, "")]
        [InlineData(HttpStatusCode.InternalServerError, "")]
        [InlineData(HttpStatusCode.InternalServerError, """{ "code": 3, "error": "Some reason" }""")]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAsync(
            HttpStatusCode statusCode,
            string json)
        {
            // given
            SetupResponse(statusCode, json);

            // when
            ValueTask<FleetPlan> retrieveTask =
                this.terraMapClient.FleetPlanClient.RetrieveFleetPlanAsync(
                    CreateFleetPlanRequest(),
                    TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<FleetPlanClientDependencyException>(retrieveTask.AsTask);
        }
    }
}
