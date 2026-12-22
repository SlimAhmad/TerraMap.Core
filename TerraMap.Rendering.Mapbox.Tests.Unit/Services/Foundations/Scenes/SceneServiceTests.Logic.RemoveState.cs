// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRemoveStateAsync()
        {
            // given
            SetupMapIsCreated();

            // when
            await this.sceneService.RemoveStateAsync(TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.DeleteMapAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotRemoveStateIfMapIsNotCreatedAsync()
        {
            // given . when
            await this.sceneService.RemoveStateAsync(TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifyNoOtherCalls();
        }
    }
}
