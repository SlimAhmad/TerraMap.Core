// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial class WebMapBroker
    {
        private string styleUrl;
        private string styleJson;

        public async ValueTask<List<MapStyle>> SelectAllStylesAsync() =>
            this.webMapConfiguration.MapStyles;

        public async ValueTask<bool> SelectIsMapboxStyleSupportedAsync() =>
            this.webMapConfiguration.AccessToken is not null;

        public async ValueTask UpdateStyleAsync(
            SceneStyle sceneStyle,
            CancellationToken cancellationToken = default)
        {
            string newStyleUrl = sceneStyle.Style.StyleUrl;
            string newStyleJson = StyleDocument.Create(sceneStyle);
            await this.map.InvokeVoidAsync("updateStyle", cancellationToken, newStyleUrl, newStyleJson);
            this.styleUrl = newStyleUrl;
            this.styleJson = newStyleJson;
        }
    }
}
