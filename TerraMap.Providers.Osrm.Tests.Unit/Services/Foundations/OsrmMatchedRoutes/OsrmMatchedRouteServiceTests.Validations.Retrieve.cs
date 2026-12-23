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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmMatchedRoutes
{
    public partial class OsrmMatchedRouteServiceTests
    {
        public static TheoryData<MatchedRouteRequest, string, string> InvalidRequests()
        {
            const string message = "Points with coordinates are required";

            return new TheoryData<MatchedRouteRequest, string, string>
            {
                { new MatchedRouteRequest(), nameof(MatchedRouteRequest.Points), message },
                {
                    new MatchedRouteRequest { Points = [null] },
                    nameof(MatchedRouteRequest.Points),
                    message
                },
                {
                    new MatchedRouteRequest { Points = [new TracePoint()] },
                    nameof(MatchedRouteRequest.Points),
                    message
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            MatchedRouteRequest nullMatchedRouteRequest = null;

            var nullOsrmMatchedRouteRequestException =
                new NullOsrmMatchedRouteRequestException(
                    message: "OSRM matched route request is null.");

            var expectedOsrmMatchedRouteValidationException =
                new OsrmMatchedRouteValidationException(
                    message: "OSRM matched route validation error occurred, fix the errors and try again.",
                    innerException: nullOsrmMatchedRouteRequestException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    nullMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmMatchedRouteValidationException actualOsrmMatchedRouteValidationException =
                await Assert.ThrowsAsync<OsrmMatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualOsrmMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedOsrmMatchedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmMatchedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            MatchedRouteRequest invalidMatchedRouteRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidOsrmMatchedRouteRequestException =
                new InvalidOsrmMatchedRouteRequestException(
                    message: "OSRM matched route request is invalid, fix the errors and try again.");

            invalidOsrmMatchedRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedOsrmMatchedRouteValidationException =
                new OsrmMatchedRouteValidationException(
                    message: "OSRM matched route validation error occurred, fix the errors and try again.",
                    innerException: invalidOsrmMatchedRouteRequestException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    invalidMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmMatchedRouteValidationException actualOsrmMatchedRouteValidationException =
                await Assert.ThrowsAsync<OsrmMatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualOsrmMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedOsrmMatchedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmMatchedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
