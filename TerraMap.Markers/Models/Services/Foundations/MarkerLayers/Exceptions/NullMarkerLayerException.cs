// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions
{
    internal class NullMarkerLayerException : Xeption
    {
        public NullMarkerLayerException(string message)
            : base(message)
        { }
    }
}
