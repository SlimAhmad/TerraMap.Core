// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAttributionsAsync()
        {
            // given
            var expectedAttributions = new List<string>();

            this.sceneServiceMock.Setup(service =>
                service.RetrieveAttributionsAsync(TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedAttributions);

            // when
            List<string> actualAttributions = await this.mapOrchestrationService.RetrieveAttributionsAsync(
                TestContext.Current.CancellationToken);

            // then
            actualAttributions.Should().BeSameAs(expectedAttributions);

            this.sceneServiceMock.Verify(service =>
                service.RetrieveAttributionsAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
