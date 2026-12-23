// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Markers.Models.Routes;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        [Fact]
        public async Task ShouldAddOrModifyRouteAsync()
        {
            // given
            var inputMarkerRoute = new MarkerRoute();

            // when
            await this.markerClient.AddOrModifyRouteAsync(inputMarkerRoute, TestContext.Current.CancellationToken);

            // then
            this.markerCoordinationServiceMock.Verify(service =>
                service.AddOrModifyRouteAsync(inputMarkerRoute, TestContext.Current.CancellationToken),
                    Times.Once);

            this.markerCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
