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
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRouteMatrices.Exceptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaRouteMatrices
{
    public partial class ValhallaRouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var valhallaMatrixResponse = new ValhallaMatrixResponse
            {
                ErrorCode = 150,
                Error = GetRandomString()
            };

            var rejectedValhallaRouteMatrixException =
                new RejectedValhallaRouteMatrixException(
                    message: "Valhalla route matrix request was rejected by the server: " +
                        $"150 {valhallaMatrixResponse.Error}");

            var expectedValhallaRouteMatrixDependencyValidationException =
                new ValhallaRouteMatrixDependencyValidationException(
                    message: "Valhalla route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedValhallaRouteMatrixException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(valhallaMatrixResponse);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteMatrixDependencyValidationException actualValhallaRouteMatrixDependencyValidationException =
                await Assert.ThrowsAsync<ValhallaRouteMatrixDependencyValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualValhallaRouteMatrixDependencyValidationException.Should().BeEquivalentTo(
                expectedValhallaRouteMatrixDependencyValidationException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteMatrixDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var failedValhallaRouteMatrixDependencyException =
                new FailedValhallaRouteMatrixDependencyException(
                    message: "Failed Valhalla route matrix dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedValhallaRouteMatrixDependencyException =
                new ValhallaRouteMatrixDependencyException(
                    message: "Valhalla route matrix dependency error occurred, contact support.",
                    innerException: failedValhallaRouteMatrixDependencyException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteMatrixDependencyException actualValhallaRouteMatrixDependencyException =
                await Assert.ThrowsAsync<ValhallaRouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualValhallaRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedValhallaRouteMatrixDependencyException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteMatrixDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var failedValhallaRouteMatrixDependencyException =
                new FailedValhallaRouteMatrixDependencyException(
                    message: "Failed Valhalla route matrix dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedValhallaRouteMatrixDependencyException =
                new ValhallaRouteMatrixDependencyException(
                    message: "Valhalla route matrix dependency error occurred, contact support.",
                    innerException: failedValhallaRouteMatrixDependencyException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteMatrixDependencyException actualValhallaRouteMatrixDependencyException =
                await Assert.ThrowsAsync<ValhallaRouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualValhallaRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedValhallaRouteMatrixDependencyException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteMatrixDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutValhallaRouteMatrixException =
                new TimeoutValhallaRouteMatrixException(
                    message: "Failed Valhalla route matrix timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedValhallaRouteMatrixDependencyException =
                new ValhallaRouteMatrixDependencyException(
                    message: "Valhalla route matrix dependency error occurred, contact support.",
                    innerException: timeoutValhallaRouteMatrixException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteMatrixDependencyException actualValhallaRouteMatrixDependencyException =
                await Assert.ThrowsAsync<ValhallaRouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualValhallaRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedValhallaRouteMatrixDependencyException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteMatrixDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(someRouteMatrixRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveRouteMatrixTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();
            var serviceException = new Exception(GetRandomString());

            var failedValhallaRouteMatrixServiceException =
                new FailedValhallaRouteMatrixServiceException(
                    message: "Failed Valhalla route matrix service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedValhallaRouteMatrixServiceException =
                new ValhallaRouteMatrixServiceException(
                    message: "Valhalla route matrix service error occurred, contact support.",
                    innerException: failedValhallaRouteMatrixServiceException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteMatrixServiceException actualValhallaRouteMatrixServiceException =
                await Assert.ThrowsAsync<ValhallaRouteMatrixServiceException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualValhallaRouteMatrixServiceException.Should().BeEquivalentTo(
                expectedValhallaRouteMatrixServiceException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostMatrixRequestAsync(
                    It.IsAny<ValhallaMatrixRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteMatrixServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
