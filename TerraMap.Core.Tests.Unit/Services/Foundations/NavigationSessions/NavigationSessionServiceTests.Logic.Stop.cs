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
        public async Task ShouldStopNavigationSessionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputValue = Guid.NewGuid();
            NavigationSession returnedValue = CreateRandomNavigationSession();
            NavigationSession expectedValue = returnedValue.DeepClone();

            this.navigationBrokerMock.Setup(broker =>
                broker.StopNavigationSessionAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationSession actualValue =
                await this.navigationSessionService.StopNavigationSessionAsync(inputValue, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.navigationBrokerMock.Verify(broker =>
                broker.StopNavigationSessionAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
