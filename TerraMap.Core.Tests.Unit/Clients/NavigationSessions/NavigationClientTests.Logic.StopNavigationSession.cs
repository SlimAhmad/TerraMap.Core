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
        public async Task ShouldStopNavigationSessionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputNavigationSessionId = Guid.NewGuid();
            NavigationSession returnedValue = new Filler<NavigationSession>().WithDates().Create();
            NavigationSession expectedValue = returnedValue.DeepClone();

            this.navigationCoordinationServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(inputNavigationSessionId, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationSession actualValue =
                await this.navigationClient.StopNavigationSessionAsync(inputNavigationSessionId, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.navigationCoordinationServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(inputNavigationSessionId, cancellationToken),
                    Times.Once);

            this.navigationCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
