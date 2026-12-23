// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Rendering.MapLibre;
using TerraMap.Rendering.MapLibre.Models.Renderers;

namespace TerraMap.Markers.Tests.Acceptance
{
    public sealed class MapLibreMarkerClientTests : MarkerClientTests
    {
        public MapLibreMarkerClientTests()
            : base(new MapLibreMapRenderer(new MapLibreMapRendererConfiguration()))
        { }
    }
}
