// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Renderers.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Raster.Models.Renderers.Exceptions
{
    public class RasterMapRendererDependencyException : Xeption, IMapRendererDependencyException
    {
        public RasterMapRendererDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
