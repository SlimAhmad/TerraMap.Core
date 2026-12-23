// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions
{
    internal class FailedMarkerLayerServiceException : Xeption
    {
        public FailedMarkerLayerServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
