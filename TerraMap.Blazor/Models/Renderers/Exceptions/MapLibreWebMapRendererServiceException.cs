// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Renderers.Exceptions;
using Xeptions;

namespace TerraMap.Blazor.Models.Renderers.Exceptions
{
    public class MapLibreWebMapRendererServiceException : Xeption, IMapRendererServiceException
    {
        public MapLibreWebMapRendererServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
