// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions
{
    internal class SceneServiceException : Xeption
    {
        public SceneServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
