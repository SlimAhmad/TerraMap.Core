// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Text.Json;
using FluentAssertions;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using Xunit;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Brokers.Mapboxes
{
    public class MapboxRouteReaderTests
    {
        [Fact]
        public void ShouldReadRouteWithEncodedPaths()
        {
            // given
            string routeJson = """
                {
                    "distance": 120.5,
                    "duration": 30.25,
                    "geometry": "_izlhA~rlgdF_{geC~ywl@_kwzCn`{nI",
                    "legs": [{
                        "distance": 120.5,
                        "duration": 30.25,
                        "steps": [{
                            "distance": 120.5,
                            "duration": 30.25,
                            "name": "Marina Road",
                            "geometry": "_izlhA~rlgdF",
                            "maneuver": {
                                "location": [-120.2, 38.5],
                                "type": "roundabout",
                                "modifier": "right",
                                "exit": 2,
                                "instruction": "Take the second exit"
                            }
                        }]
                    }]
                }
                """;

            var expectedRoute = new MapboxRoute
            {
                Distance = 120.5,
                Duration = 30.25,

                Geometry = new MapboxGeometry
                {
                    Coordinates = [[-120.2, 38.5], [-120.95, 40.7], [-126.453, 43.252]]
                },

                Legs =
                [
                    new MapboxLeg
                    {
                        Distance = 120.5,
                        Duration = 30.25,

                        Steps =
                        [
                            new MapboxStep
                            {
                                Distance = 120.5,
                                Duration = 30.25,
                                Name = "Marina Road",
                                Geometry = new MapboxGeometry { Coordinates = [[-120.2, 38.5]] },

                                Maneuver = new MapboxManeuver
                                {
                                    Location = [-120.2, 38.5],
                                    Type = "roundabout",
                                    Modifier = "right",
                                    Exit = 2,
                                    Instruction = "Take the second exit"
                                }
                            }
                        ]
                    }
                ]
            };

            // when
            MapboxRoute actualRoute = MapboxRouteReader.ReadRoute(routeJson);

            // then
            actualRoute.Should().BeEquivalentTo(expectedRoute);
        }

        [Theory]
        [InlineData("""{ "geometry": "_izlhA~rlgd" }""")]
        [InlineData("""{ "geometry": { "coordinates": [[1, 2]] } }""")]
        public void ShouldThrowJsonExceptionOnReadIfPathIsInvalid(string invalidRouteJson)
        {
            // given . when
            System.Action readRouteAction = () => MapboxRouteReader.ReadRoute(invalidRouteJson);

            // then
            readRouteAction.Should().Throw<JsonException>();
        }
    }
}
