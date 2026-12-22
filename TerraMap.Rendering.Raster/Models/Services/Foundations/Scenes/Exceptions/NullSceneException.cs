// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions
{
    public class NullSceneException : Xeption
    {
        public NullSceneException(string message)
            : base(message)
        { }
    }
}
