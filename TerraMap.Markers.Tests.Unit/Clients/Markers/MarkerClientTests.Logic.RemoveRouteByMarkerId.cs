// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        [Fact]
        public async Task ShouldRemoveRouteByMarkerIdAsync()
        {
            // given
            string inputId = GetRandomString();

            // when
            await this.markerClient.RemoveRouteByMarkerIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            this.markerCoordinationServiceMock.Verify(service =>
                service.RemoveRouteByMarkerIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            this.markerCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
