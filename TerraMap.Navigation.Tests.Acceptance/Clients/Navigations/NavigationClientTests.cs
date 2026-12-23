// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Navigation.Models.Configurations;

namespace TerraMap.Navigation.Tests.Acceptance.Clients.Navigations
{
    public partial class NavigationClientTests
    {
        private const double MetersPerDegree = 111_195;
        private static readonly Coordinate start = CreateCoordinate(eastInMeters: 0, northInMeters: 0);
        private static readonly Coordinate corner = CreateCoordinate(eastInMeters: 1000, northInMeters: 0);
        private static readonly Coordinate end = CreateCoordinate(eastInMeters: 1000, northInMeters: 800);
        private readonly FakeRouteProvider fakeRouteProvider = new FakeRouteProvider(corner);
        private readonly FakeVoiceProvider fakeVoiceProvider = new FakeVoiceProvider();

        // Starts a trip and follows the trace until the trip arrives or the trace ends.
        private async ValueTask<List<NavigationProgress>> FollowTraceAsync(List<Location> trace)
        {
            var navigationConfiguration = new NavigationConfiguration
            {
                RouteProvider = this.fakeRouteProvider,
                LocationProvider = new FakeLocationProvider(trace),
                VoiceProvider = this.fakeVoiceProvider
            };

            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.NavigationProvider = new ManagedNavigationProvider(navigationConfiguration);
            await using var terraMapClient = new TerraMapClient(terraMapConfiguration);

            var navigationRequest = new NavigationRequest
            {
                Waypoints = [end],
                Profile = RouteProfile.Driving
            };

            NavigationSession navigationSession =
                await terraMapClient.NavigationClient.StartNavigationSessionAsync(
                    navigationRequest,
                    TestContext.Current.CancellationToken);

            var progresses = new List<NavigationProgress>();

            while (progresses.Count < trace.Count - 1
                && progresses.LastOrDefault()?.Status is not NavigationStatus.Arrived)
            {
                progresses.Add(await terraMapClient.NavigationClient.RetrieveNavigationProgressAsync(
                    navigationSession.Id,
                    TestContext.Current.CancellationToken));
            }

            return progresses;
        }

        // One location every 20 meters, up to 12 meters beside the road as in a real recording.
        private static List<Location> CreateTrace(params (double East, double North)[] corners)
        {
            var random = new Random(Seed: 7);
            var startedAt = new DateTimeOffset(2026, 12, 23, 8, 0, 0, TimeSpan.Zero);
            var trace = new List<Location>();

            foreach (((double East, double North) from, (double East, double North) to) in
                corners.Zip(corners.Skip(1)))
            {
                double distance = double.Hypot(to.East - from.East, to.North - from.North);

                for (double travelled = 0; travelled <= distance; travelled += 20)
                {
                    double fraction = travelled / distance;

                    trace.Add(new Location
                    {
                        Coordinate = CreateCoordinate(
                            from.East + (to.East - from.East) * fraction + random.Next(-8, 9),
                            from.North + (to.North - from.North) * fraction + random.Next(-8, 9)),

                        RecordedAt = startedAt.AddSeconds(trace.Count * 2),
                        AccuracyInMeters = 12
                    });
                }
            }

            return trace;
        }

        private static Coordinate CreateCoordinate(double eastInMeters, double northInMeters)
        {
            return new Coordinate
            {
                Latitude = northInMeters / MetersPerDegree,
                Longitude = eastInMeters / MetersPerDegree
            };
        }
    }
}
