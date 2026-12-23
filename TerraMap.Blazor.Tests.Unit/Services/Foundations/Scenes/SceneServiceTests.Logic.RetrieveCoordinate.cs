// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveCoordinateByPointAsync()
        {
            // given
            ScreenPoint inputScreenPoint = CreateRandomScreenPoint();
            Coordinate expectedCoordinate = CreateRandomCoordinate();
            SetupMapIsCreated();

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectCoordinateAsync(inputScreenPoint, TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedCoordinate);

            // when
            Coordinate actualCoordinate = await this.sceneService.RetrieveCoordinateByPointAsync(
                inputScreenPoint,
                TestContext.Current.CancellationToken);

            // then
            actualCoordinate.Should().BeSameAs(expectedCoordinate);
            VerifyMapIsCreatedRead();

            this.webMapBrokerMock.Verify(broker =>
                broker.SelectCoordinateAsync(inputScreenPoint, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
