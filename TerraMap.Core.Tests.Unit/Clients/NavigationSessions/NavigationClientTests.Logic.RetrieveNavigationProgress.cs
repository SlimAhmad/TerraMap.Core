// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.NavigationSessions
{
    public partial class NavigationClientTests
    {
        [Fact]
        public async Task ShouldRetrieveNavigationProgressAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputNavigationSessionId = Guid.NewGuid();
            NavigationProgress returnedValue = new Filler<NavigationProgress>().WithDates().Create();
            NavigationProgress expectedValue = returnedValue.DeepClone();

            this.navigationCoordinationServiceMock.Setup(service =>
                service.RetrieveNavigationProgressAsync(inputNavigationSessionId, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationProgress actualValue =
                await this.navigationClient.RetrieveNavigationProgressAsync(
                    inputNavigationSessionId,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.navigationCoordinationServiceMock.Verify(service =>
                service.RetrieveNavigationProgressAsync(inputNavigationSessionId, cancellationToken),
                    Times.Once);

            this.navigationCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
