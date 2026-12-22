// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Renderers.Exceptions;
using Xeptions;

namespace TerraMap.Blazor.Models.Renderers.Exceptions
{
    public class WebMapRendererDependencyException : Xeption, IMapRendererDependencyException
    {
        public WebMapRendererDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
