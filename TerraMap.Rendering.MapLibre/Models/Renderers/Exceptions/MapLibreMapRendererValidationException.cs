// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Renderers.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Renderers.Exceptions
{
    public class MapLibreMapRendererValidationException : Xeption, IMapRendererValidationException
    {
        public MapLibreMapRendererValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
