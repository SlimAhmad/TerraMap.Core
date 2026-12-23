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
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.NavigationSessions
{
    public partial class NavigationSessionServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnStartIfProviderRejectsAndLogItAsync()
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();
            var providerException = new FakeNavigationProviderValidationException(GetRandomString());

            var rejectedNavigationSessionException =
                new RejectedNavigationSessionException(
                    message: "Navigation request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedNavigationSessionDependencyValidationException =
                new NavigationSessionDependencyValidationException(
                    message: "Navigation session dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedNavigationSessionException);

            this.navigationBrokerMock.Setup(broker =>
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyValidationException actualNavigationSessionDependencyValidationException =
                await Assert.ThrowsAsync<NavigationSessionDependencyValidationException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyValidationException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
