// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions
{
    public class RejectedTileException : Xeption
    {
        public RejectedTileException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
