// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveCoordinateByPointAsync()
        {
            // given
            var inputPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            MapState mapState = CreateRandomMapState();
            Coordinate expectedCoordinate = CreateRandomCoordinate();
            SetupMapState(mapState);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetCoordinateAsync(mapState, inputPoint))
                    .ReturnsAsync(expectedCoordinate);

            // when
            Coordinate actualCoordinate = await this.sceneService.RetrieveCoordinateByPointAsync(
                inputPoint,
                TestContext.Current.CancellationToken);

            // then
            actualCoordinate.Should().BeSameAs(expectedCoordinate);
            VerifyMapStateRead();

            this.geometryBrokerMock.Verify(broker =>
                broker.GetCoordinateAsync(mapState, inputPoint),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
