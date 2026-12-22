// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Renderers.Exceptions;
using Xeptions;

namespace TerraMap.Blazor.Models.Renderers.Exceptions
{
    public class WebMapRendererServiceException : Xeption, IMapRendererServiceException
    {
        public WebMapRendererServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
