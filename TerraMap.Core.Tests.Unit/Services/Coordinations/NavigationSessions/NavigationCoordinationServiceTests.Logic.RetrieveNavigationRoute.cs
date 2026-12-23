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
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Core.Tests.Unit.Services.Coordinations.NavigationSessions
{
    public partial class NavigationCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveNavigationRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            NavigationRequest inputValue = CreateRandomNavigationRequest();
            Route returnedValue = CreateRandomRoute();
            Route expectedValue = returnedValue.DeepClone();

            this.navigationOrchestrationServiceMock.Setup(service =>
                service.RetrieveNavigationRouteAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            Route actualValue =
                await this.navigationCoordinationService.RetrieveNavigationRouteAsync(
                    inputValue,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.RetrieveNavigationRouteAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
