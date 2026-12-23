// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.PlaceSuggestions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.PlaceSuggestions
{
    internal class FakePlaceSuggestionProviderServiceException : Exception, IPlaceSuggestionProviderServiceException
    {
        public FakePlaceSuggestionProviderServiceException(string message)
            : base(message)
        { }
    }
}
