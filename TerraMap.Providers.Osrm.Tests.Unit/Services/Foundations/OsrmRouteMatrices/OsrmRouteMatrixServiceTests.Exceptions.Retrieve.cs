// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmRouteMatrices
{
    public partial class OsrmRouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var osrmTableResponse = new OsrmTableResponse
            {
                Code = "TooBig",
                Message = GetRandomString()
            };

            var rejectedOsrmRouteMatrixException =
                new RejectedOsrmRouteMatrixException(
                    message: "OSRM route matrix request was rejected by the server: " +
                        $"TooBig {osrmTableResponse.Message}");

            var expectedOsrmRouteMatrixDependencyValidationException =
                new OsrmRouteMatrixDependencyValidationException(
                    message: "OSRM route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedOsrmRouteMatrixException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(osrmTableResponse);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteMatrixDependencyValidationException actualOsrmRouteMatrixDependencyValidationException =
                await Assert.ThrowsAsync<OsrmRouteMatrixDependencyValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualOsrmRouteMatrixDependencyValidationException.Should().BeEquivalentTo(
                expectedOsrmRouteMatrixDependencyValidationException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteMatrixDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
