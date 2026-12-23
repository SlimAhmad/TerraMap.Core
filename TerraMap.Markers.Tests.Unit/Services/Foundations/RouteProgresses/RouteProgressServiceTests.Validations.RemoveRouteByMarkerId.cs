// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteProgresses
{
    public partial class RouteProgressServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRemoveRouteByMarkerIdIfIdIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            var invalidRouteProgressException =
                new InvalidRouteProgressException(
                    message: "Route is invalid, fix the errors and try again.");

            invalidRouteProgressException.UpsertDataList(
                key: nameof(MarkerRoute.MarkerId),
                value: "Text is required");

            var expectedRouteProgressValidationException =
                new RouteProgressValidationException(
                    message: "Route progress validation error occurred, fix the errors and try again.",
                    innerException: invalidRouteProgressException);

            // when
            ValueTask actualTask =
                this.routeProgressService.RemoveRouteByMarkerIdAsync(invalidId, TestContext.Current.CancellationToken);

            RouteProgressValidationException actualRouteProgressValidationException =
                await Assert.ThrowsAsync<RouteProgressValidationException>(actualTask.AsTask);

            // then
            actualRouteProgressValidationException.Should().BeEquivalentTo(
                expectedRouteProgressValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteProgressValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
