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
        public async Task ShouldRemoveMarkerByIdAsync()
        {
            // given
            string inputId = GetRandomString();

            // when
            await this.markerClient.RemoveMarkerByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            this.markerOrchestrationServiceMock.Verify(service =>
                service.RemoveMarkerByIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
