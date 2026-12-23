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
        public async Task ShouldThrowValidationExceptionOnRetrieveProgressIfIdIsInvalidAndLogItAsync()
        {
            // given
            Guid invalidNavigationSessionId = Guid.Empty;

            var invalidNavigationSessionException =
                new InvalidNavigationSessionException(
                    message: "Navigation session is invalid, fix the errors and try again.");

            invalidNavigationSessionException.AddData(
                key: "Id",
                values: "Id is required");

            var expectedNavigationSessionValidationException =
                new NavigationSessionValidationException(
                    message: "Navigation session validation error occurred, fix the errors and try again.",
                    innerException: invalidNavigationSessionException);

            // when
            ValueTask<NavigationProgress> retrieveNavigationProgressTask =
                this.navigationSessionService.RetrieveNavigationProgressAsync(
                    invalidNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionValidationException actualNavigationSessionValidationException =
                await Assert.ThrowsAsync<NavigationSessionValidationException>(
                    retrieveNavigationProgressTask.AsTask);

            // then
            actualNavigationSessionValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveProgressIfNavigationIsNotSupportedAndLogItAsync()
        {
            // given
            Guid someValue = Guid.NewGuid();
            var notSupportedException = new NotSupportedException(GetRandomString());

            var notSupportedNavigationSessionException =
                new NotSupportedNavigationSessionException(
                    message: "Navigation is not supported, no navigation provider is registered.",
                    innerException: notSupportedException,
                    data: notSupportedException.Data);

            var expectedNavigationSessionValidationException =
                new NavigationSessionValidationException(
                    message: "Navigation session validation error occurred, fix the errors and try again.",
                    innerException: notSupportedNavigationSessionException);

            this.navigationBrokerMock.Setup(broker =>
                broker.GetNavigationProgressAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(notSupportedException);

            // when
            ValueTask<NavigationProgress> retrieveNavigationProgressTask =
                this.navigationSessionService.RetrieveNavigationProgressAsync(
                    someValue,
                    TestContext.Current.CancellationToken);

            NavigationSessionValidationException actualNavigationSessionValidationException =
                await Assert.ThrowsAsync<NavigationSessionValidationException>(
                    retrieveNavigationProgressTask.AsTask);

            // then
            actualNavigationSessionValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionValidationException);

            this.navigationBrokerMock.Verify(broker =>
                broker.GetNavigationProgressAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
