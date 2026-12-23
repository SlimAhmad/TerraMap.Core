// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions;

namespace TerraMap.Markers.Services.Foundations.MarkerLayers
{
    internal partial class MarkerLayerService
    {
        private static void ValidateMarkers(List<MarkerAnnotation> markers)
        {
            if (markers is null)
            {
                throw new NullMarkerLayerException(message: "Markers are null.");
            }
        }
    }
}
