// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Models.Renderers;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;
using Native = Maplibre.NativeFfi;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        private SceneStyle currentSceneStyle;

        public async ValueTask<List<MapStyle>> SelectAllStylesAsync() =>
            this.mapLibreMapRendererConfiguration.MapStyles;

        public async ValueTask<SceneStyle> SelectStyleAsync() =>
            this.currentSceneStyle;

        public ValueTask UpdateStyleAsync() =>
            UpdateStyleAsync(this.currentSceneStyle);

        public async ValueTask UpdateStyleAsync(SceneStyle sceneStyle)
        {
            Native.JsonDocument style = sceneStyle.Style.StyleUrl is null
                ? new Native.JsonDocument.Text(StyleDocument.Create(sceneStyle))
                : new Native.JsonDocument.Url(sceneStyle.Style.StyleUrl);

            await this.map.SetStyleAsync(style);
            this.currentSceneStyle = sceneStyle;
            this.sceneSources.Clear();
            this.mapLayers.Clear();
            this.sceneImages.Clear();
        }

        private static SceneStyle CreateSceneStyle(
            MapLibreMapRendererConfiguration mapLibreMapRendererConfiguration)
        {
            var sceneStyle = new SceneStyle();

            sceneStyle.Style = new MapStyle
            {
                StyleUrl = mapLibreMapRendererConfiguration.StyleUrl,
                StyleJson = mapLibreMapRendererConfiguration.StyleJson
            };

            return sceneStyle;
        }
    }
}
