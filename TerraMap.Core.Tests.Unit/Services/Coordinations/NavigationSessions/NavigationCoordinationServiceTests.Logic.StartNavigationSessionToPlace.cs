// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Core.Tests.Unit.Services.Coordinations.NavigationSessions
{
    public partial class NavigationCoordinationServiceTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldStartNavigationSessionToPlaceAsync(bool hasStop)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceRequest inputPlaceRequest = CreateRandomPlaceRequest();
            NavigationRequest inputNavigationRequest = CreateRandomNavigationRequest();
            Coordinate stopCoordinate = inputNavigationRequest.Waypoints[0];
            inputNavigationRequest.Waypoints = hasStop ? inputNavigationRequest.Waypoints : null;
            NavigationSession startedNavigationSession = CreateRandomNavigationSession();
            NavigationRequest actualNavigationRequest = null;
            var bestPlace = new Place();
            bestPlace.Coordinate = new Coordinate { Latitude = 6.6, Longitude = 3.5 };

            var expectedNavigationRequest = new NavigationRequest
            {
                Waypoints = hasStop ? [stopCoordinate, bestPlace.Coordinate] : [bestPlace.Coordinate],
                Profile = inputNavigationRequest.Profile,
                Language = inputNavigationRequest.Language
            };

            this.placeOrchestrationServiceMock.Setup(service =>
                service.RetrievePlacesOrAddressesAsync(inputPlaceRequest, cancellationToken))
                    .ReturnsAsync([bestPlace, new Place()]);

            this.navigationOrchestrationServiceMock.Setup(service =>
                service.StartNavigationSessionAsync(It.IsAny<NavigationRequest>(), cancellationToken))
                    .Callback((NavigationRequest navigationRequest, CancellationToken _) =>
                        actualNavigationRequest = navigationRequest)
                            .ReturnsAsync(startedNavigationSession);

            // when
            NavigationSession actualNavigationSession =
                await this.navigationCoordinationService.StartNavigationSessionToPlaceAsync(
                    inputPlaceRequest,
                    inputNavigationRequest,
                    cancellationToken);

            // then
            actualNavigationSession.Should().BeSameAs(startedNavigationSession);
            actualNavigationRequest.Should().BeEquivalentTo(expectedNavigationRequest);

            this.placeOrchestrationServiceMock.Verify(service =>
                service.RetrievePlacesOrAddressesAsync(inputPlaceRequest, cancellationToken),
                    Times.Once);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(It.IsAny<NavigationRequest>(), cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
