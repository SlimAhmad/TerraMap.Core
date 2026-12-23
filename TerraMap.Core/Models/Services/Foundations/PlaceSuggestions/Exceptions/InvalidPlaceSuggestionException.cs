// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions
{
    public class InvalidPlaceSuggestionException : Xeption
    {
        public InvalidPlaceSuggestionException(string message)
            : base(message)
        { }
    }
}
