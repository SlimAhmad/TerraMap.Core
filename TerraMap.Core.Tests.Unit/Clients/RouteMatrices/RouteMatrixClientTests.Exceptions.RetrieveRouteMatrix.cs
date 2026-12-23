// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Core.Models.Clients.RouteMatrices.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.RouteMatrices
{
    public partial class RouteMatrixClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedRouteMatrixClientValidationException =
                new RouteMatrixClientValidationException(
                    message: "Route matrix client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.routeMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixClient.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixClientValidationException actualRouteMatrixClientValidationException =
                await Assert.ThrowsAsync<RouteMatrixClientValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixClientValidationException.Should().BeEquivalentTo(
                expectedRouteMatrixClientValidationException);

            this.routeMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.routeMatrixServiceMock.VerifyNoOtherCalls();
        }
    }
}
