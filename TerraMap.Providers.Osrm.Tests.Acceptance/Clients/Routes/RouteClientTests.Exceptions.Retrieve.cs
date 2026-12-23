// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.Routes.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Routes.Exceptions;
using WireMock.ResponseBuilders;

namespace TerraMap.Providers.Osrm.Tests.Acceptance.Clients.Routes
{
    public sealed partial class RouteClientTests
    {
        [Theory]
        [InlineData("NoRoute", typeof(NotFoundRouteException))]
        [InlineData("NoSegment", typeof(NotFoundRouteException))]
        [InlineData("TooBig", typeof(RejectedRouteException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfServerFindsNoRouteAsync(
            string code,
            Type expectedExceptionType)
        {
            // given
            string json = $"{{ \"code\": \"{code}\", \"message\": \"Some reason\" }}";
            SetupResponse(CreateJsonResponse(HttpStatusCode.BadRequest, json));

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.terraMapClient.RouteClient.RetrieveRoutesAsync(
                    CreateRouteRequest(),
                    TestContext.Current.CancellationToken);

            RouteClientValidationException actualException =
                await Assert.ThrowsAsync<RouteClientValidationException>(retrieveRoutesTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType(expectedExceptionType);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfNoServerSupportsProfileAsync()
        {
            // given
            RouteRequest walkingRouteRequest = CreateRouteRequest();
            walkingRouteRequest.Profile = RouteProfile.Walking;

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.terraMapClient.RouteClient.RetrieveRoutesAsync(
                    walkingRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteClientValidationException actualException =
                await Assert.ThrowsAsync<RouteClientValidationException>(retrieveRoutesTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<NotSupportedRouteException>();
        }

        [Theory]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAsync(HttpStatusCode statusCode)
        {
            // given
            SetupResponse(Response.Create().WithStatusCode(statusCode));

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.terraMapClient.RouteClient.RetrieveRoutesAsync(
                    CreateRouteRequest(),
                    TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<RouteClientDependencyException>(retrieveRoutesTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerIsTooSlowAsync()
        {
            // given
            SetupResponse(Response.Create().WithDelay(TimeSpan.FromSeconds(3)));

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.terraMapClient.RouteClient.RetrieveRoutesAsync(
                    CreateRouteRequest(),
                    TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<RouteClientDependencyException>(retrieveRoutesTask.AsTask);
        }
    }
}
