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

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.OptimizedRoutes
{
    public sealed partial class OptimizedRouteClientTests
    {
        [Theory]
        [InlineData(
            HttpStatusCode.OK,
            """{ "code": "NoTrips", "message": "Why" }""",
            typeof(NotFoundOptimizedRouteException))]
        [InlineData(
            HttpStatusCode.UnprocessableEntity,
            """{ "code": "InvalidInput", "message": "Why" }""",
            typeof(RejectedOptimizedRouteException))]
        [InlineData(
            HttpStatusCode.NotFound,
            """{ "code": "ProfileNotFound", "message": "Why" }""",
            typeof(RejectedOptimizedRouteException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMapboxGivesNoResultAsync(
            HttpStatusCode statusCode,
            string json,
            Type expectedExceptionType)
        {
            // given
            SetupResponse(statusCode, json);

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
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfMapboxFailsAsync(HttpStatusCode statusCode)
        {
            // given
            SetupResponse(statusCode, json: "{ }");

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
