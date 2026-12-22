// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions
{
    internal class SceneDependencyValidationException : Xeption
    {
        public SceneDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
