// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaRoutes
{
    public partial class ValhallaRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            RouteRequest nullRouteRequest = null;

            var nullValhallaRouteRequestException =
                new NullValhallaRouteRequestException(
                    message: "Valhalla route request is null.");

            var expectedValhallaRouteValidationException =
                new ValhallaRouteValidationException(
                    message: "Valhalla route validation error occurred, fix the errors and try again.",
                    innerException: nullValhallaRouteRequestException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.valhallaRouteService.RetrieveRoutesAsync(
                    nullRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteValidationException actualValhallaRouteValidationException =
                await Assert.ThrowsAsync<ValhallaRouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualValhallaRouteValidationException.Should().BeEquivalentTo(
                expectedValhallaRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
