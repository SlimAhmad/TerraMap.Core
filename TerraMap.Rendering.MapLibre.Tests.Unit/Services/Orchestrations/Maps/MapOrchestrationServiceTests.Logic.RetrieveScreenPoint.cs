// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveScreenPointByAnchorAsync()
        {
            // given
            var inputMapAnchor = new MapAnchor();
            var expectedScreenPoint = new ScreenPoint(X: 1, Y: 2);

            this.sceneServiceMock.Setup(service =>
                service.RetrieveScreenPointByAnchorAsync(
                    inputMapAnchor,
                    TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedScreenPoint);

            // when
            ScreenPoint? actualScreenPoint = await this.mapOrchestrationService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().Be(expectedScreenPoint);

            this.sceneServiceMock.Verify(service =>
                service.RetrieveScreenPointByAnchorAsync(
                    inputMapAnchor,
                    TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
