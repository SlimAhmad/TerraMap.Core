// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRemoveFeaturesByIdsAsync()
        {
            // given
            string inputId = GetRandomString();
            List<string> inputMapFeatureIds = [GetRandomString()];

            // when
            await this.mapOrchestrationService.RemoveFeaturesByIdsAsync(
                inputId,
                inputMapFeatureIds,
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.RemoveFeaturesByIdsAsync(
                    inputId,
                    inputMapFeatureIds,
                    TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
