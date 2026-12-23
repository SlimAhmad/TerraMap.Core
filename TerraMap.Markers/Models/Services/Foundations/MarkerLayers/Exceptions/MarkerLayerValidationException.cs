// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions
{
    internal class MarkerLayerValidationException : Xeption
    {
        public MarkerLayerValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
