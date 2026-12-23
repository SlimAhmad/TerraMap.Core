// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerMovements
{
    public partial class MarkerMovementServiceTests
    {
        [Theory]
        [InlineData(-1, 0, 0, true)]
        [InlineData(1, 0.01, 90, true)]
        [InlineData(2, 0.02, 90, false)]
        [InlineData(5, 0.02, 90, false)]
        public async Task ShouldRetrieveCurrentMarkerFrameAsync(
            int movedSeconds,
            double expectedLongitude,
            double expectedRotation,
            bool expectedIsMoving)
        {
            // given
            MarkerMovement markerMovement = CreateMarkerMovement(GetRandomString());
            SetupCurrentDate(markerMovement.StartDate.AddSeconds(movedSeconds));

            this.markerMovementBrokerMock.Setup(broker =>
                broker.SelectAllMarkerMovementsAsync())
                    .ReturnsAsync([markerMovement]);

            // when
            MarkerFrame actualMarkerFrame = await this.markerMovementService.RetrieveCurrentMarkerFrameAsync(
                TestContext.Current.CancellationToken);

            // then
            MarkerAnnotation actualMarker = actualMarkerFrame.Markers.Single();
            actualMarker.Id.Should().Be(markerMovement.Marker.Id);
            actualMarker.ImageId.Should().Be(markerMovement.Marker.ImageId);
            actualMarker.Coordinate.Longitude.Should().BeApproximately(expectedLongitude, precision: 0.000001);
            actualMarker.Rotation.Should().BeApproximately(expectedRotation, precision: 0.001);
            actualMarkerFrame.IsMoving.Should().Be(expectedIsMoving);
            this.dateTimeBrokerMock.Verify(broker => broker.GetCurrentDateTimeOffsetAsync(), Times.Once);

            this.markerMovementBrokerMock.Verify(broker =>
                broker.SelectAllMarkerMovementsAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
