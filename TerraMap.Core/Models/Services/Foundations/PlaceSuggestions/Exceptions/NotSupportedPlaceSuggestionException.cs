// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions
{
    public class NotSupportedPlaceSuggestionException : Xeption
    {
        public NotSupportedPlaceSuggestionException(string message)
            : base(message)
        { }
    }
}
