// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions
{
    public class FailedOsrmMatchedRouteDependencyException : Xeption
    {
        public FailedOsrmMatchedRouteDependencyException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
