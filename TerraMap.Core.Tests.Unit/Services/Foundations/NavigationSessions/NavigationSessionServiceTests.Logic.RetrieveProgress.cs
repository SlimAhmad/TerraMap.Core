// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.NavigationSessions
{
    public partial class NavigationSessionServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveNavigationProgressAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputValue = Guid.NewGuid();
            NavigationProgress returnedValue = CreateRandomNavigationProgress();
            NavigationProgress expectedValue = returnedValue.DeepClone();

            this.navigationBrokerMock.Setup(broker =>
                broker.GetNavigationProgressAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationProgress actualValue =
                await this.navigationSessionService.RetrieveNavigationProgressAsync(inputValue, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.navigationBrokerMock.Verify(broker =>
                broker.GetNavigationProgressAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
