// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions
{
    public class FailedMapboxRouteMatrixDependencyException : Xeption
    {
        public FailedMapboxRouteMatrixDependencyException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
