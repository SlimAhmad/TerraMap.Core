// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldModifyFeaturesAsync()
        {
            // given
            string inputId = GetRandomString();
            var inputMapFeatures = new List<MapFeature>();
            var inputFeatureTransition = new FeatureTransition();

            // when
            await this.mapOrchestrationService.ModifyFeaturesAsync(
                inputId,
                inputMapFeatures,
                inputFeatureTransition,
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.ModifyFeaturesAsync(
                    inputId,
                    inputMapFeatures,
                    inputFeatureTransition,
                    TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
