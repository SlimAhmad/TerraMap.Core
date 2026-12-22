// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions
{
    public class NotSupportedSceneException : Xeption
    {
        public NotSupportedSceneException(string message)
            : base(message)
        { }
    }
}
