// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveFirstStyleOfTypeAsync()
        {
            // given
            MapStyle streetsStyle = CreateMapStyle(MapStyleType.Streets);
            MapStyle terrainStyle = CreateMapStyle(MapStyleType.Terrain);
            MapStyle otherTerrainStyle = CreateMapStyle(MapStyleType.Terrain);
            SetupStyles(streetsStyle, terrainStyle, otherTerrainStyle);

            // when
            MapStyle actualMapStyle =
                await this.sceneService.RetrieveStyleByTypeAsync(
                    MapStyleType.Terrain,
                    TestContext.Current.CancellationToken);

            // then
            actualMapStyle.Should().BeSameAs(terrainStyle);
            VerifyStylesRead();
            VerifyNoOtherCalls();
        }

        private static MapStyle CreateMapStyle(MapStyleType mapStyleType)
        {
            return new MapStyle
            {
                Id = GetRandomString(),
                Type = mapStyleType
            };
        }

        private void SetupStyles(params MapStyle[] mapStyles)
        {
            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectAllStylesAsync())
                    .ReturnsAsync([.. mapStyles]);
        }

        private void VerifyStylesRead() =>
            this.mapLibreBrokerMock.Verify(broker => broker.SelectAllStylesAsync(), Times.Once);
    }
}
