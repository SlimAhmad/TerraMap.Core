// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldTrimLineAsync()
        {
            // given
            string inputId = GetRandomString();
            string inputMapFeatureId = GetRandomString();
            double inputFraction = 0.5;
            TimeSpan inputDuration = TimeSpan.FromSeconds(1);

            // when
            await this.mapOrchestrationService.TrimLineAsync(
                inputId,
                inputMapFeatureId,
                inputFraction,
                inputDuration,
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.TrimLineAsync(
                    inputId,
                    inputMapFeatureId,
                    inputFraction,
                    inputDuration,
                    TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
