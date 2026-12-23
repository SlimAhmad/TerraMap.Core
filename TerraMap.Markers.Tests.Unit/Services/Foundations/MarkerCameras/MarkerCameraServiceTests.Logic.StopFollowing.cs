// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerCameras
{
    public partial class MarkerCameraServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldStopFollowingAsync(bool isAnimated)
        {
            // given
            SetupIsAnimated(isAnimated);

            // when
            await this.markerCameraService.StopFollowingAsync(TestContext.Current.CancellationToken);

            // then
            this.mapBrokerMock.Verify(broker => broker.UpdateMarkerCameraAsync(null), Times.Once);
            this.mapBrokerMock.Verify(broker => broker.UpdateGestureHandlerAsync(null), Times.Once);
            VerifyIsAnimatedRead();

            this.mapBrokerMock.Verify(broker =>
                broker.DeleteFollowedFeatureAsync(TestContext.Current.CancellationToken),
                    isAnimated ? Times.Once : Times.Never);

            VerifyNoOtherCalls();
        }
    }
}
