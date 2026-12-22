// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions
{
    public class FailedRasterTileServiceException : Xeption
    {
        public FailedRasterTileServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
