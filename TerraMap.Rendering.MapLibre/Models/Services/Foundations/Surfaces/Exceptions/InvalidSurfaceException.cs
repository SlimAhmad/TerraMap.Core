// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions
{
    public class InvalidSurfaceException : Xeption
    {
        public InvalidSurfaceException(string message)
            : base(message)
        { }
    }
}
