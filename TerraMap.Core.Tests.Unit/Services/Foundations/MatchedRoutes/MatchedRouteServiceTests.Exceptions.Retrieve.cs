// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.MatchedRoutes
{
    public partial class MatchedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateRandomMatchedRouteRequest();
            var providerException = new FakeMatchedRouteProviderValidationException(GetRandomString());

            var rejectedMatchedRouteException =
                new RejectedMatchedRouteException(
                    message: "Matched route request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedMatchedRouteDependencyValidationException =
                new MatchedRouteDependencyValidationException(
                    message: "Matched route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMatchedRouteException);

            SetupCapabilities(CreateMatchedRouteCapabilities());

            this.matchedRouteBrokerMock.Setup(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteDependencyValidationException actualMatchedRouteDependencyValidationException =
                await Assert.ThrowsAsync<MatchedRouteDependencyValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedMatchedRouteDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteDependencyValidationException))),
                        Times.Once);

            this.matchedRouteBrokerMock.Verify(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
