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
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.Routes.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Routes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.Routes
{
    public sealed partial class RouteClientTests
    {
        [Theory]
        [InlineData(HttpStatusCode.OK, """{ "code": "NoRoute", "routes": [] }""", typeof(NotFoundRouteException))]
        [InlineData(HttpStatusCode.OK, """{ "code": "NoSegment", "routes": [] }""", typeof(NotFoundRouteException))]
        [InlineData(
            HttpStatusCode.UnprocessableEntity,
            """{ "code": "InvalidInput", "message": "Why" }""",
            typeof(RejectedRouteException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMapboxGivesNoResultAsync(
            HttpStatusCode statusCode,
            string json,
            Type expectedExceptionType)
        {
            // given
            SetupResponse(statusCode, json);

            // when
            ValueTask<List<Route>> retrieveTask = this.terraMapClient.RouteClient.RetrieveRoutesAsync(
                CreateRouteRequest(),
                TestContext.Current.CancellationToken);

            RouteClientValidationException actualException =
                await Assert.ThrowsAsync<RouteClientValidationException>(retrieveTask.AsTask);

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
            ValueTask<List<Route>> retrieveTask = this.terraMapClient.RouteClient.RetrieveRoutesAsync(
                CreateRouteRequest(),
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<RouteClientDependencyException>(retrieveTask.AsTask);
        }
    }
}
