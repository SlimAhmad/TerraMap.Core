// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteProgresses
{
    public partial class RouteProgressServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddOrModifyRouteIfRouteIsNullAndLogItAsync()
        {
            // given
            MarkerRoute nullMarkerRoute = null;

            var nullRouteProgressException =
                new NullRouteProgressException(
                    message: "Route is null.");

            var expectedRouteProgressValidationException =
                new RouteProgressValidationException(
                    message: "Route progress validation error occurred, fix the errors and try again.",
                    innerException: nullRouteProgressException);

            // when
            ValueTask<RouteProgress> actualTask =
                this.routeProgressService.AddOrModifyRouteAsync(nullMarkerRoute, TestContext.Current.CancellationToken);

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

        [Theory]
        [InlineData(null, 0)]
        [InlineData("", -1)]
        [InlineData(" ", double.NaN)]
        public async Task ShouldThrowValidationExceptionOnAddOrModifyRouteIfRouteIsInvalidAndLogItAsync(
            string invalidText,
            double invalidWidth)
        {
            // given
            var invalidMarkerRoute = new MarkerRoute
            {
                MarkerId = invalidText,
                Coordinates = [CreateCoordinate(latitude: 0, longitude: 0)],
                RemainingColor = invalidText,
                TravelledColor = invalidText,
                Width = invalidWidth
            };

            var invalidRouteProgressException =
                new InvalidRouteProgressException(
                    message: "Route is invalid, fix the errors and try again.");

            invalidRouteProgressException.UpsertDataList(
                key: nameof(MarkerRoute.MarkerId),
                value: "Text is required");

            invalidRouteProgressException.UpsertDataList(
                key: nameof(MarkerRoute.Coordinates),
                value: "The route must have at least two places, with a latitude between -90 and 90 "
                    + "and a longitude between -180 and 180");

            invalidRouteProgressException.UpsertDataList(
                key: nameof(MarkerRoute.RemainingColor),
                value: "Text is required");

            invalidRouteProgressException.UpsertDataList(
                key: nameof(MarkerRoute.TravelledColor),
                value: "Text is required");

            invalidRouteProgressException.UpsertDataList(
                key: nameof(MarkerRoute.Width),
                value: "Value must be more than 0");

            var expectedRouteProgressValidationException =
                new RouteProgressValidationException(
                    message: "Route progress validation error occurred, fix the errors and try again.",
                    innerException: invalidRouteProgressException);

            // when
            ValueTask<RouteProgress> actualTask =
                this.routeProgressService.AddOrModifyRouteAsync(
                    invalidMarkerRoute,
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

        [Theory]
        [InlineData(91, 0)]
        [InlineData(0, -181)]
        [InlineData(double.NaN, 0)]
        public async Task ShouldThrowValidationExceptionOnAddOrModifyRouteIfPlaceIsInvalidAndLogItAsync(
            double invalidLatitude,
            double invalidLongitude)
        {
            // given
            MarkerRoute invalidMarkerRoute = CreateMarkerRoute();
            invalidMarkerRoute.Coordinates[1] = CreateCoordinate(invalidLatitude, invalidLongitude);

            var invalidRouteProgressException =
                new InvalidRouteProgressException(
                    message: "Route is invalid, fix the errors and try again.");

            invalidRouteProgressException.UpsertDataList(
                key: nameof(MarkerRoute.Coordinates),
                value: "The route must have at least two places, with a latitude between -90 and 90 "
                    + "and a longitude between -180 and 180");

            var expectedRouteProgressValidationException =
                new RouteProgressValidationException(
                    message: "Route progress validation error occurred, fix the errors and try again.",
                    innerException: invalidRouteProgressException);

            // when
            ValueTask<RouteProgress> actualTask =
                this.routeProgressService.AddOrModifyRouteAsync(
                    invalidMarkerRoute,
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
