// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions
{
    public class RejectedRouteMatrixException : Xeption
    {
        public RejectedRouteMatrixException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
