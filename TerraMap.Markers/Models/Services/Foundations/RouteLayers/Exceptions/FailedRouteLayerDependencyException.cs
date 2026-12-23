// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.RouteLayers.Exceptions
{
    internal class FailedRouteLayerDependencyException : Xeption
    {
        public FailedRouteLayerDependencyException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
