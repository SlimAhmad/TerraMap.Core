// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldStopFollowingAsync()
        {
            // given
            SetupMapIsCreated();

            // when
            await this.sceneService.StopFollowingAsync(TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.webMapBrokerMock.Verify(broker =>
                broker.DeleteFollowedFeatureAsync(TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
