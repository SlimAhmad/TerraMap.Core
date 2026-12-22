// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Renderers.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Mapbox.Models.Renderers.Exceptions
{
    public class MapboxMapRendererDependencyException : Xeption, IMapRendererDependencyException
    {
        public MapboxMapRendererDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
