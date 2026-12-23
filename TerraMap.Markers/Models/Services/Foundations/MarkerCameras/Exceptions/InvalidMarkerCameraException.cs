// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerCameras.Exceptions
{
    internal class InvalidMarkerCameraException : Xeption
    {
        public InvalidMarkerCameraException(string message)
            : base(message)
        { }
    }
}
