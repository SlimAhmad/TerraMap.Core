// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Tests.Acceptance.Models.MapTestSessions
{
    /// <summary>
    /// Connects a test with the page that the browser shows.
    /// </summary>
    public class MapTestSession
    {
        public MapLibreWebMapRendererConfiguration RendererConfiguration { get; set; }
        public MapCamera InitialCamera { get; set; }

        public TaskCompletionSource<MapLibreWebMapRenderer> Start { get; } =
            new TaskCompletionSource<MapLibreWebMapRenderer>(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
