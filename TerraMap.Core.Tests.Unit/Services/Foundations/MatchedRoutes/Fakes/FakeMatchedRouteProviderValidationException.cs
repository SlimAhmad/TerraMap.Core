// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.MatchedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.MatchedRoutes
{
    internal class FakeMatchedRouteProviderValidationException : Exception, IMatchedRouteProviderValidationException
    {
        public FakeMatchedRouteProviderValidationException(string message)
            : base(message)
        { }
    }
}
