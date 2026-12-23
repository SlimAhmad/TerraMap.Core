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
        public async Task ShouldStopNavigationSessionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputValue = Guid.NewGuid();
            NavigationSession returnedValue = CreateRandomNavigationSession();
            NavigationSession expectedValue = returnedValue.DeepClone();

            this.navigationSessionServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationSession actualValue =
                await this.navigationSessionProcessingService.StopNavigationSessionAsync(
                    inputValue,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.navigationSessionServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
