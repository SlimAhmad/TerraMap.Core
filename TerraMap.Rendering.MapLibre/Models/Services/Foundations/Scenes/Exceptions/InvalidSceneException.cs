// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions
{
    public class InvalidSceneException : Xeption
    {
        public InvalidSceneException(string message)
            : base(message)
        { }
    }
}
