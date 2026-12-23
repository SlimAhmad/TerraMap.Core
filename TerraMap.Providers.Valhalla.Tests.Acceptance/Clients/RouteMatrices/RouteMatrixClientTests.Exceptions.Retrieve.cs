// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Core.Models.Clients.RouteMatrices.Exceptions;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;

namespace TerraMap.Providers.Valhalla.Tests.Acceptance.Clients.RouteMatrices
{
    public sealed partial class RouteMatrixClientTests
    {
        [Theory]
        [InlineData(150, typeof(RejectedRouteMatrixException))]
        [InlineData(171, typeof(RejectedRouteMatrixException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfServerGivesNoResultAsync(
            int errorCode,
            Type expectedExceptionType)
        {
            // given
            SetupResponse(HttpStatusCode.BadRequest, $"{{ \"error_code\": {errorCode}, \"error\": \"Some reason\" }}");

            // when
            ValueTask<RouteMatrix> retrieveTask =
                this.terraMapClient.RouteMatrixClient.RetrieveRouteMatrixAsync(
                    CreateRouteMatrixRequest(),
                    TestContext.Current.CancellationToken);

            RouteMatrixClientValidationException actualException =
                await Assert.ThrowsAsync<RouteMatrixClientValidationException>(retrieveTask.AsTask);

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
            ValueTask<RouteMatrix> retrieveTask =
                this.terraMapClient.RouteMatrixClient.RetrieveRouteMatrixAsync(
                    CreateRouteMatrixRequest(),
                    TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<RouteMatrixClientDependencyException>(retrieveTask.AsTask);
        }
    }
}
