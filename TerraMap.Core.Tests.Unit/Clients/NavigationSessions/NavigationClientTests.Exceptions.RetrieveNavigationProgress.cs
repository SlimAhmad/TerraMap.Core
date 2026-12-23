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
        public async Task ShouldThrowValidationExceptionOnRetrieveProgressIfValidationErrorOccursAsync(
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
                service.RetrieveNavigationProgressAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<NavigationProgress> retrieveNavigationProgressTask =
                this.navigationClient.RetrieveNavigationProgressAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationClientValidationException actualNavigationClientValidationException =
                await Assert.ThrowsAsync<NavigationClientValidationException>(
                    retrieveNavigationProgressTask.AsTask);

            // then
            actualNavigationClientValidationException.Should().BeEquivalentTo(
                expectedNavigationClientValidationException);

            this.navigationCoordinationServiceMock.Verify(service =>
                service.RetrieveNavigationProgressAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.navigationCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
