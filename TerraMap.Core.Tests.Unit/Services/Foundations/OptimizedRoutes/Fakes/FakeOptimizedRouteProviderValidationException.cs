// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.OptimizedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OptimizedRoutes
{
    internal class FakeOptimizedRouteProviderValidationException : Exception, IOptimizedRouteProviderValidationException
    {
        public FakeOptimizedRouteProviderValidationException(string message)
            : base(message)
        { }
    }
}
