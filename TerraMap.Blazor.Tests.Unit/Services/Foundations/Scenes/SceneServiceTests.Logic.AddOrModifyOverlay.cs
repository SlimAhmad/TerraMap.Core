// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyOverlayAsync()
        {
            // given
            WebMapOverlay inputWebMapOverlay = CreateRandomWebMapOverlay();

            // when . then
            await VerifyOverlayIsUpdatedAsync(inputWebMapOverlay);
        }

        [Fact]
        public async Task ShouldAddOrModifyOverlayThatFollowsFeatureAsync()
        {
            // given
            WebMapOverlay inputWebMapOverlay = CreateRandomWebMapOverlay();

            inputWebMapOverlay.Anchor = new MapAnchor
            {
                SourceId = GetRandomString(),
                FeatureId = GetRandomString()
            };

            // when . then
            await VerifyOverlayIsUpdatedAsync(inputWebMapOverlay);
        }

        private async Task VerifyOverlayIsUpdatedAsync(WebMapOverlay inputWebMapOverlay)
        {
            // given
            SetupMapIsCreated();

            // when
            await this.sceneService.AddOrModifyOverlayAsync(
                inputWebMapOverlay,
                TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.webMapBrokerMock.Verify(broker =>
                broker.UpdateOverlayAsync(inputWebMapOverlay, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
