// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Models.Clients.MatchedRoutes.Exceptions;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Acceptance.Clients.MatchedRoutes
{
    public sealed partial class MatchedRouteClientTests
    {
        [Theory]
        [InlineData("NoMatch", typeof(NotFoundMatchedRouteException))]
        [InlineData("TooBig", typeof(RejectedMatchedRouteException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfServerGivesNoResultAsync(
            string code,
            Type expectedExceptionType)
        {
            // given
            SetupResponse(HttpStatusCode.BadRequest, $"{{ \"code\": \"{code}\", \"message\": \"Some reason\" }}");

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
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAsync(HttpStatusCode statusCode)
        {
            // given
            SetupResponse(statusCode, json: string.Empty);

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
