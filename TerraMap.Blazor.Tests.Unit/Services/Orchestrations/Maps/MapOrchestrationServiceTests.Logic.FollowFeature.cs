// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Renderers;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldFollowFeatureAsync()
        {
            // given
            string inputId = GetRandomString();
            string inputMapFeatureId = GetRandomString();
            FeatureCamera inputFeatureCamera = CreateRandomFeatureCamera();

            // when
            await this.mapOrchestrationService.FollowFeatureAsync(
                inputId,
                inputMapFeatureId,
                inputFeatureCamera,
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.FollowFeatureAsync(
                    inputId,
                    inputMapFeatureId,
                    inputFeatureCamera,
                    TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
