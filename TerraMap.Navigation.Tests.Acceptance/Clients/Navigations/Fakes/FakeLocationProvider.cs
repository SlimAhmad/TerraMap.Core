// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Navigation.Tests.Acceptance.Clients.Navigations
{
    internal class FakeLocationProvider : ILocationProvider
    {
        private readonly List<Location> trace;

        public FakeLocationProvider(List<Location> trace) =>
            this.trace = trace;

        public string Name => "Fake";
        public LocationCapabilities Capabilities { get; } = new LocationCapabilities();

        public async ValueTask<Location> GetLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default)
        {
            return this.trace.First(location =>
                locationRequest.RecordedAfter is null
                    || location.RecordedAt > locationRequest.RecordedAfter);
        }
    }
}
