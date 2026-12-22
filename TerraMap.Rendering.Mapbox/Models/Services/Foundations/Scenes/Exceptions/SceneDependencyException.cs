// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.Mapbox.Models.Services.Foundations.Scenes.Exceptions
{
    internal class SceneDependencyException : Xeption
    {
        public SceneDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
