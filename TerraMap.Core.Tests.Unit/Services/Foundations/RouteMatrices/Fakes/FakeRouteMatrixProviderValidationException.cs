// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.RouteMatrices.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.RouteMatrices
{
    internal class FakeRouteMatrixProviderValidationException : Exception, IRouteMatrixProviderValidationException
    {
        public FakeRouteMatrixProviderValidationException(string message)
            : base(message)
        { }
    }
}
