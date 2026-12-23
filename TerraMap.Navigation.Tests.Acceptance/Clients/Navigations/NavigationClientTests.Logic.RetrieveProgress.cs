// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;

namespace TerraMap.Navigation.Tests.Acceptance.Clients.Navigations
{
    public partial class NavigationClientTests
    {
        [Fact]
        public async Task ShouldGuideTravellerToDestinationAsync()
        {
            // given
            List<Location> trace = CreateTrace((0, 0), (1000, 0), (1000, 800));

            // when
            List<NavigationProgress> progresses = await FollowTraceAsync(trace);

            // then
            progresses[^1].Status.Should().Be(NavigationStatus.Arrived);
            progresses[^1].RemainingDistanceInMeters.Should().BeLessThanOrEqualTo(25);

            progresses.SkipLast(1).Should().OnlyContain(progress =>
                progress.Status == NavigationStatus.OnRoute);

            progresses[10].CurrentStep.RoadName.Should().Be("First Street");
            progresses[10].NextStep.RoadName.Should().Be("Second Street");
            progresses[70].CurrentStep.RoadName.Should().Be("Second Street");
            this.fakeRouteProvider.RouteRequests.Should().ContainSingle();
            this.fakeVoiceProvider.SpokenTexts.Should().HaveCount(4);
            this.fakeVoiceProvider.SpokenTexts[0].Should().EndWith("meters, turn left onto Second Street.");
            this.fakeVoiceProvider.SpokenTexts[1].Should().Be("Turn left onto Second Street.");
            this.fakeVoiceProvider.SpokenTexts[2].Should().EndWith("meters, you will arrive.");
            this.fakeVoiceProvider.SpokenTexts[3].Should().Be("You will arrive.");
        }

        [Fact]
        public async Task ShouldRerouteTravellerWhoMissesTurnAsync()
        {
            // given
            // Turns back soon after the new route, because driving on would need another one.
            List<Location> trace = CreateTrace((0, 0), (1120, 0), (1000, 0), (1000, 800));

            // when
            List<NavigationProgress> progresses = await FollowTraceAsync(trace);

            // then
            progresses[^1].Status.Should().Be(NavigationStatus.Arrived);

            progresses.Where(progress => progress.Status == NavigationStatus.Rerouted)
                .Should().ContainSingle();

            this.fakeRouteProvider.RouteRequests.Should().HaveCount(2);

            this.fakeRouteProvider.RouteRequests[1].Waypoints[0].Longitude.Should()
                .BeGreaterThan(corner.Longitude);
        }
    }
}
