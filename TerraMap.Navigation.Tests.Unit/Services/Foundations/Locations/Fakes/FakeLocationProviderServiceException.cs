// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Locations.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Locations
{
    internal class FakeLocationProviderServiceException : Exception, ILocationProviderServiceException
    {
        public FakeLocationProviderServiceException(string message)
            : base(message)
        { }
    }
}
