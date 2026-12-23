// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions
{
    public class FailedOptimizedRouteDependencyException : Xeption
    {
        public FailedOptimizedRouteDependencyException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
