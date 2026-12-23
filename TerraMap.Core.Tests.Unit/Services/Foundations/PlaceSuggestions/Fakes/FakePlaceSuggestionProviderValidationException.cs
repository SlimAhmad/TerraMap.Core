// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.PlaceSuggestions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.PlaceSuggestions
{
    internal class FakePlaceSuggestionProviderValidationException :
        Exception,
        IPlaceSuggestionProviderValidationException
    {
        public FakePlaceSuggestionProviderValidationException(string message)
            : base(message)
        { }
    }
}
