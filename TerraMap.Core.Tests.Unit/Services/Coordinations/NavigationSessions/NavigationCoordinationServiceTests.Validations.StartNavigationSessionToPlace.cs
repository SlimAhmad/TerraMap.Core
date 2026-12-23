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
using TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Coordinations.NavigationSessions
{
    public partial class NavigationCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnStartToPlaceIfNavigationRequestIsNullAndLogItAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreateRandomPlaceRequest();
            NavigationRequest nullNavigationRequest = null;

            var nullNavigationCoordinationException =
                new NullNavigationCoordinationException(message: "Navigation request is null.");

            var expectedNavigationCoordinationValidationException =
                new NavigationCoordinationValidationException(
                    message: "Navigation coordination validation error occurred, fix the errors and try again.",
                    innerException: nullNavigationCoordinationException);

            // when
            ValueTask<NavigationSession> navigationTask =
                this.navigationCoordinationService.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest,
                    nullNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationValidationException actualNavigationCoordinationValidationException =
                await Assert.ThrowsAsync<NavigationCoordinationValidationException>(
                    navigationTask.AsTask);

            // then
            actualNavigationCoordinationValidationException.Should().BeEquivalentTo(
                expectedNavigationCoordinationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStartToPlaceIfPlaceIsNotFoundAndLogItAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreateRandomPlaceRequest();
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();

            this.placeOrchestrationServiceMock.Setup(service =>
                service.RetrievePlacesOrAddressesAsync(somePlaceRequest, It.IsAny<CancellationToken>()))
                    .ReturnsAsync([]);

            var notFoundNavigationCoordinationException =
                new NotFoundNavigationCoordinationException(message: "Could not find a place to navigate to.");

            var expectedNavigationCoordinationValidationException =
                new NavigationCoordinationValidationException(
                    message: "Navigation coordination validation error occurred, fix the errors and try again.",
                    innerException: notFoundNavigationCoordinationException);

            // when
            ValueTask<NavigationSession> navigationTask =
                this.navigationCoordinationService.StartNavigationSessionToPlaceAsync(
                    somePlaceRequest,
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationValidationException actualNavigationCoordinationValidationException =
                await Assert.ThrowsAsync<NavigationCoordinationValidationException>(
                    navigationTask.AsTask);

            // then
            actualNavigationCoordinationValidationException.Should().BeEquivalentTo(
                expectedNavigationCoordinationValidationException);

            this.placeOrchestrationServiceMock.Verify(service =>
                service.RetrievePlacesOrAddressesAsync(somePlaceRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
