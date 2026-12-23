// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerMovements
{
    public partial class MarkerMovementServiceTests
    {
        [Fact]
        public async Task ShouldRemoveMarkerByIdAsync()
        {
            // given
            string inputId = GetRandomString();

            // when
            await this.markerMovementService.RemoveMarkerByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            this.markerMovementBrokerMock.Verify(broker =>
                broker.DeleteMarkerMovementByIdAsync(inputId),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
