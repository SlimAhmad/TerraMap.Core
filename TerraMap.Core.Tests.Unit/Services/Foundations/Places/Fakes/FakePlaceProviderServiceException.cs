// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Places.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Places
{
    internal class FakePlaceProviderServiceException : Exception, IPlaceProviderServiceException
    {
        public FakePlaceProviderServiceException(string message)
            : base(message)
        { }
    }
}
