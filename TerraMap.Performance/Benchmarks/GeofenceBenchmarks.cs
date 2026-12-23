// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;

namespace TerraMap.Performance.Benchmarks
{
    public class GeofenceBenchmarks
    {
        private readonly TerraMapClient terraMapClient = new TerraMapClient(new TerraMapConfiguration());
        private readonly Coordinate coordinate = new Coordinate { Latitude = 0, Longitude = 0.5 };
        private List<Geofence> geofences;

        [Params(100, 1_000)]
        public int Geofences { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            this.geofences = Enumerable.Range(0, Geofences)
                .Select(geofence => new Geofence
                {
                    Id = geofence.ToString(),
                    Name = "Depot",
                    Center = new Coordinate { Latitude = 0, Longitude = (double)geofence / Geofences },
                    RadiusInMeters = 200
                })
                    .ToList();
        }

        [Benchmark(Description = "Check one location against all geofences")]
        public ValueTask<List<Geofence>> RetrieveGeofencesByCoordinateAsync() =>
            this.terraMapClient.GeofenceClient.RetrieveGeofencesByCoordinateAsync(this.geofences, this.coordinate);

        [GlobalCleanup]
        public async Task CleanUpAsync() =>
            await this.terraMapClient.DisposeAsync();
    }
}
