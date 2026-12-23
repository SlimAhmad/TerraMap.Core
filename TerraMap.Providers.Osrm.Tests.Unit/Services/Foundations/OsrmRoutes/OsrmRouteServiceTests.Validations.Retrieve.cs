// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmRoutes
{
    public partial class OsrmRouteServiceTests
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

            var nullOsrmRouteRequestException =
                new NullOsrmRouteRequestException(
                    message: "OSRM route request is null.");

            var expectedOsrmRouteValidationException =
                new OsrmRouteValidationException(
                    message: "OSRM route validation error occurred, fix the errors and try again.",
                    innerException: nullOsrmRouteRequestException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.osrmRouteService.RetrieveRoutesAsync(
                    nullRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteValidationException actualOsrmRouteValidationException =
                await Assert.ThrowsAsync<OsrmRouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualOsrmRouteValidationException.Should().BeEquivalentTo(
                expectedOsrmRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteValidationException))),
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
            var invalidOsrmRouteRequestException =
                new InvalidOsrmRouteRequestException(
                    message: "OSRM route request is invalid, fix the errors and try again.");

            invalidOsrmRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedOsrmRouteValidationException =
                new OsrmRouteValidationException(
                    message: "OSRM route validation error occurred, fix the errors and try again.",
                    innerException: invalidOsrmRouteRequestException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.osrmRouteService.RetrieveRoutesAsync(
                    invalidRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteValidationException actualOsrmRouteValidationException =
                await Assert.ThrowsAsync<OsrmRouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualOsrmRouteValidationException.Should().BeEquivalentTo(
                expectedOsrmRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
