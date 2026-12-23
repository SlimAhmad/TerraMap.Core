// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.RouteMatrices.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.RouteMatrices
{
    internal class FakeRouteMatrixProviderServiceException : Exception, IRouteMatrixProviderServiceException
    {
        public FakeRouteMatrixProviderServiceException(string message)
            : base(message)
        { }
    }
}
