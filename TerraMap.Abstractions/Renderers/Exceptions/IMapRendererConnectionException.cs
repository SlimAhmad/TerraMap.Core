// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Renderers.Exceptions
{
    /// <summary>
    /// Marks the exception of a renderer that needs an internet connection and has none. The same call
    /// can succeed once the device is connected again.
    /// </summary>
    public interface IMapRendererConnectionException : IMapRendererDependencyException
    { }
}
