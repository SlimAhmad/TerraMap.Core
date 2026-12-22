// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions
{
    public class RejectedOpenStreetMapTileException : Xeption
    {
        public RejectedOpenStreetMapTileException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
