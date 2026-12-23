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
using TerraMap.Core.Models.Services.Processings.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Routes
{
    public partial class RouteProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfValidationErrorOccursAndLogItAsync(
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
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeProcessingService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteProcessingDependencyValidationException actualRouteProcessingDependencyValidationException =
                await Assert.ThrowsAsync<RouteProcessingDependencyValidationException>(
                    retrieveRoutesTask.AsTask);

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
    }
}
