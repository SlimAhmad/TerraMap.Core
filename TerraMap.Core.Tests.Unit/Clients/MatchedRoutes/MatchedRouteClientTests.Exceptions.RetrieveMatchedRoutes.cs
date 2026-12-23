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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Models.Clients.MatchedRoutes.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.MatchedRoutes
{
    public partial class MatchedRouteClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = new Filler<MatchedRouteRequest>().WithDates().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedMatchedRouteClientValidationException =
                new MatchedRouteClientValidationException(
                    message: "Matched route client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.matchedRouteServiceMock.Setup(service =>
                service.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteClient.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteClientValidationException actualMatchedRouteClientValidationException =
                await Assert.ThrowsAsync<MatchedRouteClientValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteClientValidationException.Should().BeEquivalentTo(
                expectedMatchedRouteClientValidationException);

            this.matchedRouteServiceMock.Verify(service =>
                service.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.matchedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = new Filler<MatchedRouteRequest>().WithDates().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedMatchedRouteClientDependencyException =
                new MatchedRouteClientDependencyException(
                    message: "Matched route client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.matchedRouteServiceMock.Setup(service =>
                service.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteClient.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteClientDependencyException actualMatchedRouteClientDependencyException =
                await Assert.ThrowsAsync<MatchedRouteClientDependencyException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteClientDependencyException.Should().BeEquivalentTo(
                expectedMatchedRouteClientDependencyException);

            this.matchedRouteServiceMock.Verify(service =>
                service.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.matchedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = new Filler<MatchedRouteRequest>().WithDates().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedMatchedRouteClientServiceException =
                new MatchedRouteClientServiceException(
                    message: "Matched route client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.matchedRouteServiceMock.Setup(service =>
                service.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteClient.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteClientServiceException actualMatchedRouteClientServiceException =
                await Assert.ThrowsAsync<MatchedRouteClientServiceException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteClientServiceException.Should().BeEquivalentTo(
                expectedMatchedRouteClientServiceException);

            this.matchedRouteServiceMock.Verify(service =>
                service.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.matchedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = new Filler<MatchedRouteRequest>().WithDates().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.matchedRouteServiceMock.Setup(service =>
                service.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteClient.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
