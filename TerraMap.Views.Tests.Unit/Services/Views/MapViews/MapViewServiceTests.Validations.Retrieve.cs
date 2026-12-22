// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Views.Models.Views.MapViews;
using TerraMap.Views.Models.Views.MapViews.Exceptions;

namespace TerraMap.Views.Tests.Unit.Services.Views.MapViews
{
    public partial class MapViewServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMapSourceIdIsInvalidAndLogItAsync(
            string invalidMapSourceId)
        {
            // given
            var invalidMapViewException =
                new InvalidMapViewException(
                    message: "Invalid map view. Please correct the errors and try again.");

            invalidMapViewException.AddData(
                key: "mapSourceId",
                values: "Text is required");

            var expectedMapViewValidationException =
                new MapViewValidationException(
                    message: "Map view validation error occurred, fix the errors and try again.",
                    innerException: invalidMapViewException);

            this.capabilityClientMock.Setup(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateRandomMapCapabilities());

            // when
            ValueTask<MapView> retrieveMapViewTask =
                this.mapViewService.RetrieveMapViewAsync(
                    invalidMapSourceId,
                    TestContext.Current.CancellationToken);

            MapViewValidationException actualMapViewValidationException =
                await Assert.ThrowsAsync<MapViewValidationException>(
                    retrieveMapViewTask.AsTask);

            // then
            actualMapViewValidationException.Should().BeEquivalentTo(
                expectedMapViewValidationException);

            this.capabilityClientMock.Verify(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapViewValidationException))),
                        Times.Once);

            this.capabilityClientMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileProviderIsNotFoundAndLogItAsync()
        {
            // given
            string someMapSourceId = GetRandomString();
            var emptyMapCapabilities = new MapCapabilities();

            var notFoundMapViewException =
                new NotFoundMapViewException(
                    message: "Couldn't find a tile provider. Give one to the TerraMap client and try again.");

            var expectedMapViewValidationException =
                new MapViewValidationException(
                    message: "Map view validation error occurred, fix the errors and try again.",
                    innerException: notFoundMapViewException);

            this.capabilityClientMock.Setup(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(emptyMapCapabilities);

            // when
            ValueTask<MapView> retrieveMapViewTask =
                this.mapViewService.RetrieveMapViewAsync(
                    someMapSourceId,
                    TestContext.Current.CancellationToken);

            MapViewValidationException actualMapViewValidationException =
                await Assert.ThrowsAsync<MapViewValidationException>(
                    retrieveMapViewTask.AsTask);

            // then
            actualMapViewValidationException.Should().BeEquivalentTo(
                expectedMapViewValidationException);

            this.capabilityClientMock.Verify(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapViewValidationException))),
                        Times.Once);

            this.capabilityClientMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
