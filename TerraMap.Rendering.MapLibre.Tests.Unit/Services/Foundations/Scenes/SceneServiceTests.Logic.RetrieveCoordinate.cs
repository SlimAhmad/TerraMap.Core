// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveCoordinateByPointAsync()
        {
            // given
            var inputPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            Coordinate expectedCoordinate = CreateRandomCoordinate();
            SetupMapIsCreated();

            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectCoordinateAsync(inputPoint))
                    .ReturnsAsync(expectedCoordinate);

            // when
            Coordinate actualCoordinate = await this.sceneService.RetrieveCoordinateByPointAsync(
                inputPoint,
                TestContext.Current.CancellationToken);

            // then
            actualCoordinate.Should().BeSameAs(expectedCoordinate);
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.SelectCoordinateAsync(inputPoint),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
