// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions
{
    public class FailedSurfaceServiceException : Xeption
    {
        public FailedSurfaceServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
