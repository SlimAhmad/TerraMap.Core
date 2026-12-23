// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerLayers
{
    public partial class MarkerLayerServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldRetrieveIsAnimatedAsync(bool expectedIsAnimated)
        {
            // given
            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsAnimatedAsync())
                    .ReturnsAsync(expectedIsAnimated);

            // when
            bool actualIsAnimated =
                await this.markerLayerService.RetrieveIsAnimatedAsync(TestContext.Current.CancellationToken);

            // then
            actualIsAnimated.Should().Be(expectedIsAnimated);
            this.mapBrokerMock.Verify(broker => broker.SelectIsAnimatedAsync(), Times.Once);
            VerifyNoOtherCalls();
        }
    }
}
