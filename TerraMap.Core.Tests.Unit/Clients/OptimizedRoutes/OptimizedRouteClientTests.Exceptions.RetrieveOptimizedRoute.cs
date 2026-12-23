// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Core.Models.Clients.OptimizedRoutes.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.OptimizedRoutes
{
    public partial class OptimizedRouteClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = new Filler<OptimizedRouteRequest>().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedOptimizedRouteClientValidationException =
                new OptimizedRouteClientValidationException(
                    message: "Optimized route client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.optimizedRouteServiceMock.Setup(service =>
                service.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteClient.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteClientValidationException actualOptimizedRouteClientValidationException =
                await Assert.ThrowsAsync<OptimizedRouteClientValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteClientValidationException.Should().BeEquivalentTo(
                expectedOptimizedRouteClientValidationException);

            this.optimizedRouteServiceMock.Verify(service =>
                service.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.optimizedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = new Filler<OptimizedRouteRequest>().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedOptimizedRouteClientDependencyException =
                new OptimizedRouteClientDependencyException(
                    message: "Optimized route client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.optimizedRouteServiceMock.Setup(service =>
                service.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteClient.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteClientDependencyException actualOptimizedRouteClientDependencyException =
                await Assert.ThrowsAsync<OptimizedRouteClientDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteClientDependencyException.Should().BeEquivalentTo(
                expectedOptimizedRouteClientDependencyException);

            this.optimizedRouteServiceMock.Verify(service =>
                service.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.optimizedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = new Filler<OptimizedRouteRequest>().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedOptimizedRouteClientServiceException =
                new OptimizedRouteClientServiceException(
                    message: "Optimized route client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.optimizedRouteServiceMock.Setup(service =>
                service.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteClient.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteClientServiceException actualOptimizedRouteClientServiceException =
                await Assert.ThrowsAsync<OptimizedRouteClientServiceException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteClientServiceException.Should().BeEquivalentTo(
                expectedOptimizedRouteClientServiceException);

            this.optimizedRouteServiceMock.Verify(service =>
                service.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.optimizedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = new Filler<OptimizedRouteRequest>().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.optimizedRouteServiceMock.Setup(service =>
                service.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteClient.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
