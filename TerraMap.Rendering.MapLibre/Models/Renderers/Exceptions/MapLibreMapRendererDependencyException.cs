// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Renderers.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Renderers.Exceptions
{
    public class MapLibreMapRendererDependencyException : Xeption, IMapRendererDependencyException
    {
        public MapLibreMapRendererDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
