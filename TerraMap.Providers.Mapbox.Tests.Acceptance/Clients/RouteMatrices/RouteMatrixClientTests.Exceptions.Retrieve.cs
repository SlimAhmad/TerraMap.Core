// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.RouteMatrices.Exceptions;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.RouteMatrices
{
    public sealed partial class RouteMatrixClientTests
    {
        [Theory]
        [InlineData(
            HttpStatusCode.UnprocessableEntity,
            """{ "code": "InvalidInput", "message": "Why" }""",
            typeof(RejectedRouteMatrixException))]
        [InlineData(
            HttpStatusCode.NotFound,
            """{ "code": "ProfileNotFound", "message": "Why" }""",
            typeof(RejectedRouteMatrixException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMapboxGivesNoResultAsync(
            HttpStatusCode statusCode,
            string json,
            Type expectedExceptionType)
        {
            // given
            SetupResponse(statusCode, json);

            // when
            ValueTask<RouteMatrix> retrieveTask = this.terraMapClient.RouteMatrixClient.RetrieveRouteMatrixAsync(
                CreateRouteMatrixRequest(),
                TestContext.Current.CancellationToken);

            RouteMatrixClientValidationException actualException =
                await Assert.ThrowsAsync<RouteMatrixClientValidationException>(retrieveTask.AsTask);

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
            ValueTask<RouteMatrix> retrieveTask = this.terraMapClient.RouteMatrixClient.RetrieveRouteMatrixAsync(
                CreateRouteMatrixRequest(),
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<RouteMatrixClientDependencyException>(retrieveTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfVehicleHasLimitsAsync()
        {
            // given
            RouteMatrixRequest routeMatrixRequest = CreateRouteMatrixRequest();
            routeMatrixRequest.Vehicle = new RouteVehicle { HeightInMeters = 3.8 };

            // when
            ValueTask<RouteMatrix> retrieveTask = this.terraMapClient.RouteMatrixClient.RetrieveRouteMatrixAsync(
                routeMatrixRequest,
                TestContext.Current.CancellationToken);

            RouteMatrixClientValidationException actualException =
                await Assert.ThrowsAsync<RouteMatrixClientValidationException>(retrieveTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<NotSupportedRouteMatrixException>();
            this.wireMockServer.LogEntries.Should().BeEmpty();
        }
    }
}
