// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Routes.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Routes
{
    internal class FakeRouteProviderValidationException : Exception, IRouteProviderValidationException
    {
        public FakeRouteProviderValidationException(string message)
            : base(message)
        { }
    }
}
