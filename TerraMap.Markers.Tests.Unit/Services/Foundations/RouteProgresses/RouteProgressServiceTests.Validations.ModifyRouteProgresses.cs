// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteProgresses
{
    public partial class RouteProgressServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyRouteProgressesIfMarkersAreNullAndLogItAsync()
        {
            // given
            List<MarkerAnnotation> nullMarkers = null;

            var nullRouteProgressException =
                new NullRouteProgressException(
                    message: "Markers are null.");

            var expectedRouteProgressValidationException =
                new RouteProgressValidationException(
                    message: "Route progress validation error occurred, fix the errors and try again.",
                    innerException: nullRouteProgressException);

            // when
            ValueTask<List<RouteProgress>> actualTask =
                this.routeProgressService.ModifyRouteProgressesAsync(
                    nullMarkers,
                    TestContext.Current.CancellationToken);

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
