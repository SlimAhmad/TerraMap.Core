// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyStyleAsync()
        {
            // given
            SceneStyle inputSceneStyle = CreateRandomSceneStyle();
            SetupMapIsCreated();

            // when
            await this.sceneService.ModifyStyleAsync(inputSceneStyle, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.webMapBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(inputSceneStyle, CancellationToken.None),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldModifyStyleOfMapboxIfItIsSupportedAsync()
        {
            // given
            SceneStyle inputSceneStyle = CreateRandomSceneStyle();
            inputSceneStyle.Style.StyleUrl = "mapbox://styles/mapbox/outdoors-v12";
            SetupMapIsCreated();

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectIsMapboxStyleSupportedAsync())
                    .ReturnsAsync(true);

            // when
            await this.sceneService.ModifyStyleAsync(inputSceneStyle, TestContext.Current.CancellationToken);

            // then
            this.webMapBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(inputSceneStyle, CancellationToken.None),
                    Times.Once);
        }

        private static SceneStyle CreateRandomSceneStyle()
        {
            return new SceneStyle
            {
                Style = new MapStyle
                {
                    Id = GetRandomString(),
                    Name = GetRandomString(),
                    StyleUrl = GetRandomString()
                },

                TileCapabilities = new TileCapabilities()
            };
        }
    }
}
