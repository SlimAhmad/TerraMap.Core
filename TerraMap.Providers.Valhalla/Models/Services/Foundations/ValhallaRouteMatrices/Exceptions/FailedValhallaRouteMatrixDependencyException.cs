// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRouteMatrices.Exceptions
{
    public class FailedValhallaRouteMatrixDependencyException : Xeption
    {
        public FailedValhallaRouteMatrixDependencyException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
