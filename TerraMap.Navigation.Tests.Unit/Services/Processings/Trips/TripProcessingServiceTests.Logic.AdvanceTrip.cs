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
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Brokers.Geometries;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Trips
{
    public partial class TripProcessingServiceTests
    {
        [Fact]
        public async Task ShouldAdvanceTripAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            Location inputLocation = CreateRandomLocation();
            SetupPosition(storedTrip, distanceFromStart: 1250, distanceFromRoute: 5);

            // when
            Trip actualTrip =
                await this.tripProcessingService.AdvanceTripAsync(
                    storedTrip.Id,
                    inputLocation,
                    cancellationToken);

            // then
            actualTrip.Location.Should().BeSameAs(inputLocation);
            actualTrip.Status.Should().Be(NavigationStatus.OnRoute);
            actualTrip.RouteCoordinate.Should().NotBeNull();
            actualTrip.CurrentStep.ManeuverType.Should().Be(RouteManeuverType.Turn);
            actualTrip.NextStep.ManeuverType.Should().Be(RouteManeuverType.Arrive);
            actualTrip.DistanceToNextStepInMeters.Should().Be(750);
            actualTrip.RemainingDistanceInMeters.Should().Be(750);
            actualTrip.RemainingDuration.Should().Be(TimeSpan.FromSeconds(150));
            actualTrip.VoiceInstruction.Should().BeNull();

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(storedTrip, cancellationToken),
                    Times.Once);
        }

        [Theory]
        [InlineData(480, null)]
        [InlineData(526, "In 470 meters, turn left onto Main Street.")]
        [InlineData(970, "Turn left onto Main Street.")]
        [InlineData(1960, "You will arrive.")]
        public async Task ShouldAnnounceNextStepOnceOnAdvanceAsync(double travelledDistance, string expectedText)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            Location inputLocation = CreateRandomLocation();
            SetupPosition(storedTrip, distanceFromStart: travelledDistance, distanceFromRoute: 0);

            // when
            Trip actualTrip =
                await this.tripProcessingService.AdvanceTripAsync(
                    storedTrip.Id,
                    inputLocation,
                    cancellationToken);

            // then
            actualTrip.Location.Should().BeSameAs(inputLocation);
            actualTrip.VoiceInstruction?.Text.Should().Be(expectedText);

            Trip nextTrip =
                await this.tripProcessingService.AdvanceTripAsync(
                    storedTrip.Id,
                    inputLocation,
                    cancellationToken);

            nextTrip.VoiceInstruction.Should().BeNull();

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(storedTrip, cancellationToken),
                    Times.Exactly(2));
        }

        [Fact]
        public async Task ShouldAnnounceProviderInstructionOnAdvanceAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            storedTrip.Route.Legs[0].Steps[1].Instruction = GetRandomString();
            Location inputLocation = CreateRandomLocation();
            SetupPosition(storedTrip, distanceFromStart: 980, distanceFromRoute: 0);

            // when
            Trip actualTrip =
                await this.tripProcessingService.AdvanceTripAsync(
                    storedTrip.Id,
                    inputLocation,
                    cancellationToken);

            // then
            actualTrip.Location.Should().BeSameAs(inputLocation);
            actualTrip.VoiceInstruction.Text.Should().Be(storedTrip.Route.Legs[0].Steps[1].Instruction);
            actualTrip.VoiceInstruction.Language.Should().Be(storedTrip.Request.Language);

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(storedTrip, cancellationToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldNotRepeatInstructionOnAdvanceIfLocationJumpsBackAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            Location inputLocation = CreateRandomLocation();
            storedTrip.Settings.InstructionDistancesInMeters = [1500, 50];
            var actualTexts = new List<string>();

            // when
            foreach (double travelledDistance in new double[] { 970, 1010, 990, 1015, 1960 })
            {
                SetupPosition(storedTrip, distanceFromStart: travelledDistance, distanceFromRoute: 0);

                Trip actualTrip =
                    await this.tripProcessingService.AdvanceTripAsync(
                        storedTrip.Id,
                        inputLocation,
                        cancellationToken);

                actualTexts.Add(actualTrip.VoiceInstruction?.Text);
            }

            // then
            actualTexts.Should().Equal(
                "Turn left onto Main Street.",
                "In 990 meters, you will arrive.",
                null,
                null,
                "You will arrive.");

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(storedTrip, cancellationToken),
                    Times.Exactly(5));
        }

        [Theory]
        [InlineData(null, "Turn left onto Marina.", "In 470 meters, turn left onto Marina.")]
        [InlineData("en-GB", "Turn left onto Marina.", "In 470 meters, turn left onto Marina.")]
        [InlineData("en", "A1 begins here.", "In 470 meters, A1 begins here.")]
        [InlineData("fr", "Tournez à gauche.", "Tournez à gauche.")]
        public async Task ShouldSayDistanceToProviderInstructionOnAdvanceIfStepIsFarAsync(
            string language,
            string instruction,
            string expectedText)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            storedTrip.Request.Language = language;
            storedTrip.Route.Legs[0].Steps[1].Instruction = instruction;
            Location inputLocation = CreateRandomLocation();
            SetupPosition(storedTrip, distanceFromStart: 526, distanceFromRoute: 0);

            // when
            Trip actualTrip =
                await this.tripProcessingService.AdvanceTripAsync(
                    storedTrip.Id,
                    inputLocation,
                    cancellationToken);

            // then
            actualTrip.VoiceInstruction.Text.Should().Be(expectedText);
            actualTrip.VoiceInstruction.Language.Should().Be(language);

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(storedTrip, cancellationToken),
                    Times.Once);
        }

        [Theory]
        [InlineData(RouteManeuverDirection.Straight)]
        [InlineData(RouteManeuverDirection.None)]
        public async Task ShouldSayContinueOnAdvanceIfTurnGoesStraightAsync(RouteManeuverDirection direction)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            storedTrip.Route.Legs[0].Steps[1].ManeuverDirection = direction;
            Location inputLocation = CreateRandomLocation();
            SetupPosition(storedTrip, distanceFromStart: 970, distanceFromRoute: 0);

            // when
            Trip actualTrip =
                await this.tripProcessingService.AdvanceTripAsync(
                    storedTrip.Id,
                    inputLocation,
                    cancellationToken);

            // then
            actualTrip.VoiceInstruction.Text.Should().Be("Continue straight onto Main Street.");

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(storedTrip, cancellationToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldArriveOnAdvanceAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            Location inputLocation = CreateRandomLocation();
            SetupPosition(storedTrip, distanceFromStart: 1980, distanceFromRoute: 0);

            // when
            Trip actualTrip =
                await this.tripProcessingService.AdvanceTripAsync(
                    storedTrip.Id,
                    inputLocation,
                    cancellationToken);

            // then
            actualTrip.Location.Should().BeSameAs(inputLocation);
            actualTrip.Status.Should().Be(NavigationStatus.Arrived);

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(storedTrip, cancellationToken),
                    Times.Once);
        }

        [Theory]
        [InlineData(0, 51, NavigationStatus.OnRoute, 1)]
        [InlineData(1, 51, NavigationStatus.OffRoute, 2)]
        [InlineData(1, 50, NavigationStatus.OnRoute, 0)]
        public async Task ShouldLeaveRouteOnAdvanceIfEnoughLocationsAreOffRouteAsync(
            int offRouteLocationCount,
            double distanceFromRoute,
            NavigationStatus expectedStatus,
            int expectedOffRouteLocationCount)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            storedTrip.OffRouteLocationCount = offRouteLocationCount;
            Location inputLocation = CreateRandomLocation();
            SetupPosition(storedTrip, distanceFromStart: 100, distanceFromRoute: distanceFromRoute);

            // when
            Trip actualTrip =
                await this.tripProcessingService.AdvanceTripAsync(
                    storedTrip.Id,
                    inputLocation,
                    cancellationToken);

            // then
            actualTrip.Location.Should().BeSameAs(inputLocation);
            actualTrip.Status.Should().Be(expectedStatus);
            actualTrip.OffRouteLocationCount.Should().Be(expectedOffRouteLocationCount);

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(storedTrip, cancellationToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldAllowInaccurateLocationOnAdvanceAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            Location inputLocation = CreateRandomLocation();
            inputLocation.AccuracyInMeters = 80;
            SetupPosition(storedTrip, distanceFromStart: 100, distanceFromRoute: 80);

            // when
            Trip actualTrip =
                await this.tripProcessingService.AdvanceTripAsync(
                    storedTrip.Id,
                    inputLocation,
                    cancellationToken);

            // then
            actualTrip.Location.Should().BeSameAs(inputLocation);
            actualTrip.OffRouteLocationCount.Should().Be(0);

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(storedTrip, cancellationToken),
                    Times.Once);
        }
    }
}
