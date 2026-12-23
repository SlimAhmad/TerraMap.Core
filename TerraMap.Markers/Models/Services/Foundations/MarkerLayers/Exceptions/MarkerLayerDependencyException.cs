// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions
{
    internal class MarkerLayerDependencyException : Xeption
    {
        public MarkerLayerDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
