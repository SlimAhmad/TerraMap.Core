// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.MatchedRoutes.Exceptions;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.MatchedRoutes
{
    public sealed partial class MatchedRouteClientTests
    {
        [Theory]
        [InlineData(HttpStatusCode.OK, """{ "code": "NoMatch" }""", typeof(NotFoundMatchedRouteException))]
        [InlineData(HttpStatusCode.OK, """{ "code": "NoSegment" }""", typeof(NotFoundMatchedRouteException))]
        [InlineData(
            HttpStatusCode.UnprocessableEntity,
            """{ "code": "InvalidInput", "message": "Why" }""",
            typeof(RejectedMatchedRouteException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMapboxGivesNoResultAsync(
            HttpStatusCode statusCode,
            string json,
            Type expectedExceptionType)
        {
            // given
            SetupResponse(statusCode, json);

            // when
            ValueTask<List<MatchedRoute>> retrieveTask =
                this.terraMapClient.MatchedRouteClient.RetrieveMatchedRoutesAsync(
                    CreateMatchedRouteRequest(),
                    TestContext.Current.CancellationToken);

            MatchedRouteClientValidationException actualException =
                await Assert.ThrowsAsync<MatchedRouteClientValidationException>(retrieveTask.AsTask);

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
            ValueTask<List<MatchedRoute>> retrieveTask =
                this.terraMapClient.MatchedRouteClient.RetrieveMatchedRoutesAsync(
                    CreateMatchedRouteRequest(),
                    TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<MatchedRouteClientDependencyException>(retrieveTask.AsTask);
        }
    }
}
