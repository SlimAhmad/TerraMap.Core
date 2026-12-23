// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Core.Models.Clients.OptimizedRoutes.Exceptions;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Valhalla.Tests.Acceptance.Clients.OptimizedRoutes
{
    public sealed partial class OptimizedRouteClientTests
    {
        [Theory]
        [InlineData("NoTrips", typeof(NotFoundOptimizedRouteException))]
        [InlineData("TooBig", typeof(RejectedOptimizedRouteException))]
        [InlineData("InvalidQuery", typeof(RejectedOptimizedRouteException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfServerGivesNoResultAsync(
            string code,
            Type expectedExceptionType)
        {
            // given
            SetupResponse(HttpStatusCode.BadRequest, $"{{ \"code\": \"{code}\", \"message\": \"Some reason\" }}");

            // when
            ValueTask<OptimizedRoute> retrieveTask =
                this.terraMapClient.OptimizedRouteClient.RetrieveOptimizedRouteAsync(
                    CreateOptimizedRouteRequest(),
                    TestContext.Current.CancellationToken);

            OptimizedRouteClientValidationException actualException =
                await Assert.ThrowsAsync<OptimizedRouteClientValidationException>(retrieveTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType(expectedExceptionType);
        }

        [Theory]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAsync(HttpStatusCode statusCode)
        {
            // given
            SetupResponse(statusCode, json: string.Empty);

            // when
            ValueTask<OptimizedRoute> retrieveTask =
                this.terraMapClient.OptimizedRouteClient.RetrieveOptimizedRouteAsync(
                    CreateOptimizedRouteRequest(),
                    TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<OptimizedRouteClientDependencyException>(retrieveTask.AsTask);
        }
    }
}
