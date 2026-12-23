// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Services.Foundations.RouteLayers.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteLayers
{
    public partial class RouteLayerServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyRouteProgressIfProgressIsNullAndLogItAsync()
        {
            // given
            RouteProgress nullRouteProgress = null;

            var nullRouteLayerException =
                new NullRouteLayerException(
                    message: "Route is null.");

            var expectedRouteLayerValidationException =
                new RouteLayerValidationException(
                    message: "Route layer validation error occurred, fix the errors and try again.",
                    innerException: nullRouteLayerException);

            // when
            ValueTask actualTask =
                this.routeLayerService.ModifyRouteProgressAsync(
                    nullRouteProgress,
                    TimeSpan.Zero,
                    TestContext.Current.CancellationToken);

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
