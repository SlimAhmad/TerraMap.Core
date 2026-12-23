// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTrips
{
    public partial class MapboxTripServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTripUpdateByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputTripId = Guid.NewGuid();
            MapboxTripProgress mapboxTripProgress = CreateMapboxTripProgress(legCount: 1);
            Route expectedRoute = MapboxRouteMappings.MapToRoute(mapboxTripProgress.Route);

            var expectedTripUpdate = new MapboxTripUpdate
            {
                Progress = new NavigationProgress
                {
                    NavigationSessionId = inputTripId,
                    Status = NavigationStatus.OnRoute,
                    Route = expectedRoute,

                    Location = new Location
                    {
                        Coordinate = new Coordinate { Latitude = 6.51, Longitude = 3.41 },
                        RecordedAt = mapboxTripProgress.RawLocation.Time,
                        AccuracyInMeters = 5,
                        HeadingInDegrees = 90,
                        SpeedInMetersPerSecond = 14,
                        AltitudeInMeters = 40
                    },

                    RouteCoordinate = new Coordinate { Latitude = 6.52, Longitude = 3.42 },
                    CurrentStep = expectedRoute.Legs[0].Steps[0],
                    NextStep = expectedRoute.Legs[0].Steps[1],
                    DistanceToNextStepInMeters = 120,
                    RemainingDistanceInMeters = 900,
                    RemainingDuration = TimeSpan.FromSeconds(75)
                },

                VoiceInstruction = new VoiceInstruction
                {
                    Text = mapboxTripProgress.VoiceAnnouncement,
                    Language = mapboxTripProgress.VoiceLanguage
                }
            };

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.GetTripProgressByIdAsync(inputTripId, cancellationToken))
                    .ReturnsAsync(mapboxTripProgress);

            // when
            MapboxTripUpdate actualTripUpdate =
                await this.mapboxTripService.RetrieveTripUpdateByIdAsync(inputTripId, cancellationToken);

            // then
            actualTripUpdate.Should().BeEquivalentTo(expectedTripUpdate);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.GetTripProgressByIdAsync(inputTripId, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("Initialized", false, 1, NavigationStatus.OnRoute)]
        [InlineData("Uncertain", false, 1, NavigationStatus.OnRoute)]
        [InlineData("Tracking", true, 1, NavigationStatus.Rerouted)]
        [InlineData("OffRoute", false, 1, NavigationStatus.OffRoute)]
        [InlineData("Complete", false, 0, NavigationStatus.OnRoute)]
        [InlineData("Complete", false, 1, NavigationStatus.Arrived)]
        public async Task ShouldRetrieveTripStatusByIdAsync(
            string state,
            bool isRerouted,
            int legIndex,
            NavigationStatus expectedNavigationStatus)
        {
            // given
            Guid someTripId = Guid.NewGuid();
            MapboxTripProgress mapboxTripProgress = CreateMapboxTripProgress(legCount: 2);
            mapboxTripProgress.State = Enum.Parse<MapboxTripState>(state);
            mapboxTripProgress.IsRerouted = isRerouted;
            mapboxTripProgress.LegIndex = legIndex;
            mapboxTripProgress.VoiceAnnouncement = null;

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxTripProgress);

            // when
            MapboxTripUpdate actualTripUpdate =
                await this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            // then
            actualTripUpdate.VoiceInstruction.Should().BeNull();
            actualTripUpdate.Progress.Status.Should().Be(expectedNavigationStatus);

            (actualTripUpdate.Progress.RouteCoordinate is null).Should().Be(
                expectedNavigationStatus is NavigationStatus.OffRoute);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNextStepOfNextLegByIdAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            MapboxTripProgress mapboxTripProgress = CreateMapboxTripProgress(legCount: 2);
            mapboxTripProgress.StepIndex = 2;
            Route expectedRoute = MapboxRouteMappings.MapToRoute(mapboxTripProgress.Route);

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxTripProgress);

            // when
            MapboxTripUpdate actualTripUpdate =
                await this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            // then
            actualTripUpdate.Progress.CurrentStep.Should().BeEquivalentTo(expectedRoute.Legs[0].Steps[2]);
            actualTripUpdate.Progress.NextStep.Should().BeEquivalentTo(expectedRoute.Legs[1].Steps[0]);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoNextStepOnLastStepByIdAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            MapboxTripProgress mapboxTripProgress = CreateMapboxTripProgress(legCount: 1);
            mapboxTripProgress.StepIndex = 2;

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxTripProgress);

            // when
            MapboxTripUpdate actualTripUpdate =
                await this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            // then
            actualTripUpdate.Progress.NextStep.Should().BeNull();

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        private static MapboxTripProgress CreateMapboxTripProgress(int legCount)
        {
            return new MapboxTripProgress
            {
                State = MapboxTripState.Tracking,
                Route = CreateMapboxRoute(legCount),
                StepDistanceRemaining = 120,
                DistanceRemaining = 900,
                DurationRemaining = 75,

                RawLocation = new MapboxLocation
                {
                    Latitude = 6.51,
                    Longitude = 3.41,
                    Time = DateTimeOffset.UtcNow,
                    Accuracy = 5,
                    Bearing = 90,
                    Speed = 14,
                    Altitude = 40
                },

                EnhancedLocation = new MapboxLocation { Latitude = 6.52, Longitude = 3.42 },
                VoiceAnnouncement = GetRandomString(),
                VoiceLanguage = GetRandomString()
            };
        }
    }
}
