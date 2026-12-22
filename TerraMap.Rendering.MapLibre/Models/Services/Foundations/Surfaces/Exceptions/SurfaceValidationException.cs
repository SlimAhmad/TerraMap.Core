// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions
{
    internal class SurfaceValidationException : Xeption
    {
        public SurfaceValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
