// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRemoveOverlayByIdIfIdIsInvalidAndLogItAsync(string invalidId)
        {
            // given
            var innerSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            innerSceneException.UpsertDataList(
                key: "Id",
                value: "Text is required");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: innerSceneException);

            // when
            ValueTask sceneTask = this.sceneService.RemoveOverlayByIdAsync(
                invalidId,
                TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(sceneTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
