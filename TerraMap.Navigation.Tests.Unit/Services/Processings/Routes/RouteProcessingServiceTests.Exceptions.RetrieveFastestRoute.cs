// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Processings.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Routes
{
    public partial class RouteProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveFastestIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();

            var expectedRouteProcessingDependencyValidationException =
                new RouteProcessingDependencyValidationException(
                    message: "Route processing dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.routeServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Route> retrieveFastestRouteTask =
                this.routeProcessingService.RetrieveFastestRouteAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteProcessingDependencyValidationException actualRouteProcessingDependencyValidationException =
                await Assert.ThrowsAsync<RouteProcessingDependencyValidationException>(
                    retrieveFastestRouteTask.AsTask);

            // then
            actualRouteProcessingDependencyValidationException.Should().BeEquivalentTo(
                expectedRouteProcessingDependencyValidationException);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveFastestIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();

            var expectedRouteProcessingDependencyException =
                new RouteProcessingDependencyException(
                    message: "Route processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.routeServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Route> retrieveFastestRouteTask =
                this.routeProcessingService.RetrieveFastestRouteAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteProcessingDependencyException actualRouteProcessingDependencyException =
                await Assert.ThrowsAsync<RouteProcessingDependencyException>(
                    retrieveFastestRouteTask.AsTask);

            // then
            actualRouteProcessingDependencyException.Should().BeEquivalentTo(
                expectedRouteProcessingDependencyException);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
