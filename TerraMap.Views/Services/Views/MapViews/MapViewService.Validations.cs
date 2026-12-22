// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Views.Models.Views.MapViews.Exceptions;

namespace TerraMap.Views.Services.Views.MapViews
{
    internal partial class MapViewService
    {
        private static void ValidateMapSourceId(string mapSourceId)
        {
            if (string.IsNullOrWhiteSpace(mapSourceId))
            {
                var invalidMapViewException = new InvalidMapViewException(
                    message: "Invalid map view. Please correct the errors and try again.");

                invalidMapViewException.AddData(
                    key: nameof(mapSourceId),
                    values: "Text is required");

                throw invalidMapViewException;
            }
        }

        private static void ValidateTileProviderExists(MapCapabilities mapCapabilities)
        {
            if (mapCapabilities.Tiles is null)
            {
                throw new NotFoundMapViewException(
                    message: "Couldn't find a tile provider. Give one to the TerraMap client and try again.");
            }
        }
    }
}
