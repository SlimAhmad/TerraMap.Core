// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Moq;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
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

            this.mapLibreBrokerMock.Verify(broker =>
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

        [Fact]
        public async Task ShouldRemoveStateIfUserHasLeftPageAsync()
        {
            // given
            SetupMapIsCreated();

            this.mapLibreBrokerMock.Setup(broker =>
                broker.DeleteMapAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new JSDisconnectedException(GetRandomString()));

            // when
            await this.sceneService.RemoveStateAsync(TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.DeleteMapAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
