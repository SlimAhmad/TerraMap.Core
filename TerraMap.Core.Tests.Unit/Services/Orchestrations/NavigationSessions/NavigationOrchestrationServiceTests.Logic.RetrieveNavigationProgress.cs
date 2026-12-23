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
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.NavigationSessions
{
    public partial class NavigationOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveNavigationProgressAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputValue = Guid.NewGuid();
            NavigationProgress returnedValue = CreateRandomNavigationProgress();
            NavigationProgress expectedValue = returnedValue.DeepClone();

            this.navigationSessionProcessingServiceMock.Setup(service =>
                service.RetrieveNavigationProgressAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationProgress actualValue =
                await this.navigationOrchestrationService.RetrieveNavigationProgressAsync(
                    inputValue,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.navigationSessionProcessingServiceMock.Verify(service =>
                service.RetrieveNavigationProgressAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
