// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.NavigationSessions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.NavigationSessions
{
    public partial class NavigationSessionProcessingServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveNavigationProgressAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputValue = Guid.NewGuid();
            NavigationProgress returnedValue = CreateRandomNavigationProgress();
            NavigationProgress expectedValue = returnedValue.DeepClone();

            this.navigationSessionServiceMock.Setup(service =>
                service.RetrieveNavigationProgressAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationProgress actualValue =
                await this.navigationSessionProcessingService.RetrieveNavigationProgressAsync(
                    inputValue,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.navigationSessionServiceMock.Verify(service =>
                service.RetrieveNavigationProgressAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldStopNavigationSessionIfTripHasArrivedAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputNavigationSessionId = Guid.NewGuid();
            NavigationProgress returnedNavigationProgress = CreateRandomNavigationProgress();
            returnedNavigationProgress.Status = NavigationStatus.Arrived;

            this.navigationSessionServiceMock.Setup(service =>
                service.RetrieveNavigationProgressAsync(inputNavigationSessionId, cancellationToken))
                    .ReturnsAsync(returnedNavigationProgress);

            // when
            NavigationProgress actualNavigationProgress =
                await this.navigationSessionProcessingService.RetrieveNavigationProgressAsync(
                    inputNavigationSessionId,
                    cancellationToken);

            // then
            actualNavigationProgress.Should().BeSameAs(returnedNavigationProgress);

            this.navigationSessionServiceMock.Verify(service =>
                service.RetrieveNavigationProgressAsync(inputNavigationSessionId, cancellationToken),
                    Times.Once);

            this.navigationSessionServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(inputNavigationSessionId, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
