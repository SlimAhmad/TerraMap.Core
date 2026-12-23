// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Places.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Places
{
    internal class FakePlaceProviderValidationException : Exception, IPlaceProviderValidationException
    {
        public FakePlaceProviderValidationException(string message)
            : base(message)
        { }
    }
}
