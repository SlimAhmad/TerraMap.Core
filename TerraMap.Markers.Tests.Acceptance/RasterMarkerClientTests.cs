// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Markers.Tests.Acceptance
{
    public sealed class RasterMarkerClientTests : MarkerClientTests
    {
        public RasterMarkerClientTests()
            : base(new RasterMapRenderer(new RasterMapRendererConfiguration()))
        { }
    }
}
