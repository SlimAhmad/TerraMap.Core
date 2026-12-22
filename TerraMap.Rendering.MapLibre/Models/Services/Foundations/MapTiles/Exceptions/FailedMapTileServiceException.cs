// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions
{
    public class FailedMapTileServiceException : Xeption
    {
        public FailedMapTileServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
