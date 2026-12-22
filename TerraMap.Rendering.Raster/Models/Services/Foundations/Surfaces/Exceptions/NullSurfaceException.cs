// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions
{
    public class NullSurfaceException : Xeption
    {
        public NullSurfaceException(string message)
            : base(message)
        { }
    }
}
