// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveCoordinateByPointAsync()
        {
            // given
            var inputScreenPoint = new ScreenPoint(X: 1, Y: 2);
            var expectedCoordinate = new Coordinate();

            this.sceneServiceMock.Setup(service =>
                service.RetrieveCoordinateByPointAsync(
                    inputScreenPoint,
                    TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedCoordinate);

            // when
            Coordinate actualCoordinate = await this.mapOrchestrationService.RetrieveCoordinateByPointAsync(
                inputScreenPoint,
                TestContext.Current.CancellationToken);

            // then
            actualCoordinate.Should().BeSameAs(expectedCoordinate);

            this.sceneServiceMock.Verify(service =>
                service.RetrieveCoordinateByPointAsync(
                    inputScreenPoint,
                    TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
