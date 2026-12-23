// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteLayers.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteLayers
{
    public partial class RouteLayerServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRemoveRouteByMarkerIdIfIdIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            var invalidRouteLayerException =
                new InvalidRouteLayerException(
                    message: "Route is invalid, fix the errors and try again.");

            invalidRouteLayerException.UpsertDataList(
                key: nameof(MarkerRoute.MarkerId),
                value: "Text is required");

            var expectedRouteLayerValidationException =
                new RouteLayerValidationException(
                    message: "Route layer validation error occurred, fix the errors and try again.",
                    innerException: invalidRouteLayerException);

            // when
            ValueTask actualTask =
                this.routeLayerService.RemoveRouteByMarkerIdAsync(invalidId, TestContext.Current.CancellationToken);

            RouteLayerValidationException actualRouteLayerValidationException =
                await Assert.ThrowsAsync<RouteLayerValidationException>(actualTask.AsTask);

            // then
            actualRouteLayerValidationException.Should().BeEquivalentTo(
                expectedRouteLayerValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteLayerValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
