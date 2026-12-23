// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.NavigationSessions.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.NavigationSessions
{
    public partial class NavigationClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnStartToPlaceIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            PlaceRequest somePlaceRequest = new Filler<PlaceRequest>().Create();
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedNavigationClientValidationException =
                new NavigationClientValidationException(
                    message: "Navigation client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.navigationCoordinationServiceMock.Setup(service =>
                service.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest,
                    someNavigationRequest,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<NavigationSession> startNavigationSessionToPlaceTask =
                this.navigationClient.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest, someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationClientValidationException actualNavigationClientValidationException =
                await Assert.ThrowsAsync<NavigationClientValidationException>(
                    startNavigationSessionToPlaceTask.AsTask);

            // then
            actualNavigationClientValidationException.Should().BeEquivalentTo(
                expectedNavigationClientValidationException);

            this.navigationCoordinationServiceMock.Verify(service =>
                service.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest,
                    someNavigationRequest,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.navigationCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStartToPlaceIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            PlaceRequest somePlaceRequest = new Filler<PlaceRequest>().Create();
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedNavigationClientDependencyException =
                new NavigationClientDependencyException(
                    message: "Navigation client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.navigationCoordinationServiceMock.Setup(service =>
                service.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest,
                    someNavigationRequest,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> startNavigationSessionToPlaceTask =
                this.navigationClient.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest, someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationClientDependencyException actualNavigationClientDependencyException =
                await Assert.ThrowsAsync<NavigationClientDependencyException>(
                    startNavigationSessionToPlaceTask.AsTask);

            // then
            actualNavigationClientDependencyException.Should().BeEquivalentTo(
                expectedNavigationClientDependencyException);

            this.navigationCoordinationServiceMock.Verify(service =>
                service.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest,
                    someNavigationRequest,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.navigationCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStartToPlaceIfServiceErrorOccursAsync()
        {
            // given
            PlaceRequest somePlaceRequest = new Filler<PlaceRequest>().Create();
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedNavigationClientServiceException =
                new NavigationClientServiceException(
                    message: "Navigation client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.navigationCoordinationServiceMock.Setup(service =>
                service.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest,
                    someNavigationRequest,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> startNavigationSessionToPlaceTask =
                this.navigationClient.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest, someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationClientServiceException actualNavigationClientServiceException =
                await Assert.ThrowsAsync<NavigationClientServiceException>(
                    startNavigationSessionToPlaceTask.AsTask);

            // then
            actualNavigationClientServiceException.Should().BeEquivalentTo(
                expectedNavigationClientServiceException);

            this.navigationCoordinationServiceMock.Verify(service =>
                service.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest,
                    someNavigationRequest,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.navigationCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnStartToPlaceAsync()
        {
            // given
            PlaceRequest somePlaceRequest = new Filler<PlaceRequest>().Create();
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.navigationCoordinationServiceMock.Setup(service =>
                service.StartNavigationSessionToPlaceAsync(somePlaceRequest, someNavigationRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> startNavigationSessionToPlaceTask =
                this.navigationClient.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest,
                    someNavigationRequest,
                    cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    startNavigationSessionToPlaceTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
