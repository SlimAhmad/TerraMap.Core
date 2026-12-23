// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.NavigationSessions.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.NavigationSessions
{
    public partial class NavigationClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnStopIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();
            var innerException = validationException.InnerException as Xeption;

            var expectedNavigationClientValidationException =
                new NavigationClientValidationException(
                    message: "Navigation client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.navigationCoordinationServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationClient.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationClientValidationException actualNavigationClientValidationException =
                await Assert.ThrowsAsync<NavigationClientValidationException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationClientValidationException.Should().BeEquivalentTo(
                expectedNavigationClientValidationException);

            this.navigationCoordinationServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.navigationCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStopIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedNavigationClientDependencyException =
                new NavigationClientDependencyException(
                    message: "Navigation client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.navigationCoordinationServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationClient.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationClientDependencyException actualNavigationClientDependencyException =
                await Assert.ThrowsAsync<NavigationClientDependencyException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationClientDependencyException.Should().BeEquivalentTo(
                expectedNavigationClientDependencyException);

            this.navigationCoordinationServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.navigationCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
