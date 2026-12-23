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
        public static TheoryData<RouteRequest, string, string> InvalidRequests()
        {
            return new TheoryData<RouteRequest, string, string>
            {
                {
                    new RouteRequest(),
                    nameof(RouteRequest.Waypoints),
                    "Coordinates are required"
                },
                {
                    new RouteRequest { Waypoints = [null] },
                    nameof(RouteRequest.Waypoints),
                    "Coordinates are required"
                }
            };
        }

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

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            RouteRequest invalidRouteRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidValhallaRouteRequestException =
                new InvalidValhallaRouteRequestException(
                    message: "Valhalla route request is invalid, fix the errors and try again.");

            invalidValhallaRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedValhallaRouteValidationException =
                new ValhallaRouteValidationException(
                    message: "Valhalla route validation error occurred, fix the errors and try again.",
                    innerException: invalidValhallaRouteRequestException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.valhallaRouteService.RetrieveRoutesAsync(
                    invalidRouteRequest,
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
