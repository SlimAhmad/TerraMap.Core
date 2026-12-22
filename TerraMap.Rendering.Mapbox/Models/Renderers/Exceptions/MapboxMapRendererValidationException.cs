// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Renderers.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Mapbox.Models.Renderers.Exceptions
{
    public class MapboxMapRendererValidationException : Xeption, IMapRendererValidationException
    {
        public MapboxMapRendererValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
