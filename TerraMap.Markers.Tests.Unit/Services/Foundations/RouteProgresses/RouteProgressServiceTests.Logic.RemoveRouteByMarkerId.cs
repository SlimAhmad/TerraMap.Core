// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteProgresses
{
    public partial class RouteProgressServiceTests
    {
        [Fact]
        public async Task ShouldRemoveRouteByMarkerIdAsync()
        {
            // given
            string inputId = GetRandomString();

            // when
            await this.routeProgressService.RemoveRouteByMarkerIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            this.routeProgressBrokerMock.Verify(broker =>
                broker.DeleteRouteProgressByMarkerIdAsync(inputId),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
