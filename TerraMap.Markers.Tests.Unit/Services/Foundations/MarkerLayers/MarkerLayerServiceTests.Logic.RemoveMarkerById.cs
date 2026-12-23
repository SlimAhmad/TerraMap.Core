// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerLayers
{
    public partial class MarkerLayerServiceTests
    {
        [Theory]
        [InlineData(true, 1)]
        [InlineData(false, 0)]
        public async Task ShouldRemoveMarkerByIdIfLayerIsCreatedAsync(bool isLayerCreated, int expectedCallCount)
        {
            // given
            string inputId = GetRandomString();
            SetupIsLayerCreated(isLayerCreated);

            // when
            await this.markerLayerService.RemoveMarkerByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            VerifyIsLayerCreatedRead();

            this.mapBrokerMock.Verify(broker =>
                broker.DeleteFeatureByIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Exactly(expectedCallCount));

            VerifyNoOtherCalls();
        }
    }
}
