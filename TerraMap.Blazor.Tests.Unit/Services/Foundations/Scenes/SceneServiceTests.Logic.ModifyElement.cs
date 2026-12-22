// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Moq;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyElementAsync()
        {
            // given
            var inputMapElement = new ElementReference(GetRandomString());

            // when
            await this.sceneService.ModifyElementAsync(inputMapElement, TestContext.Current.CancellationToken);

            // then
            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateElementAsync(inputMapElement),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
