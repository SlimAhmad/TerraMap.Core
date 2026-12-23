// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Microsoft.JSInterop;
using Moq;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRemoveOverlayByIdAsync()
        {
            // given
            string inputId = GetRandomString();
            SetupMapIsCreated();

            // when
            await this.sceneService.RemoveOverlayByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifyOverlayDeleted(inputId);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotRemoveOverlayByIdIfMapIsAlreadyRemovedAsync()
        {
            // given
            string inputId = GetRandomString();

            // when
            await this.sceneService.RemoveOverlayByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemoveOverlayByIdIfUserHasLeftPageAsync()
        {
            // given
            string inputId = GetRandomString();
            SetupMapIsCreated();

            this.webMapBrokerMock.Setup(broker =>
                broker.DeleteOverlayByIdAsync(inputId, TestContext.Current.CancellationToken))
                    .ThrowsAsync(new JSDisconnectedException(GetRandomString()));

            // when
            await this.sceneService.RemoveOverlayByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifyOverlayDeleted(inputId);
            VerifyNoOtherCalls();
        }

        private void VerifyOverlayDeleted(string webMapOverlayId)
        {
            this.webMapBrokerMock.Verify(broker =>
                broker.DeleteOverlayByIdAsync(webMapOverlayId, TestContext.Current.CancellationToken),
                    Times.Once);
        }
    }
}
