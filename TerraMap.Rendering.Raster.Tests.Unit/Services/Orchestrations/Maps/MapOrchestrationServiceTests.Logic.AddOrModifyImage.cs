// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Annotations;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyImageAsync()
        {
            // given
            var inputMapImage = new MapImage();

            // when
            await this.mapOrchestrationService.AddOrModifyImageAsync(
                inputMapImage,
                TestContext.Current.CancellationToken);

            // then
            this.surfaceServiceMock.Verify(service =>
                service.AddOrModifyImageAsync(inputMapImage, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
