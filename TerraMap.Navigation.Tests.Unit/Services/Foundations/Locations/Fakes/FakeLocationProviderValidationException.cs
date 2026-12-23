// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Locations.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Locations
{
    internal class FakeLocationProviderValidationException : Exception, ILocationProviderValidationException
    {
        public FakeLocationProviderValidationException(string message)
            : base(message)
        { }
    }
}
