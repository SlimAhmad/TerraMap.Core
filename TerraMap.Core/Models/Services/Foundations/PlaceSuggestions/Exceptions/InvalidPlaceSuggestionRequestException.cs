// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions
{
    public class InvalidPlaceSuggestionRequestException : Xeption
    {
        public InvalidPlaceSuggestionRequestException(string message)
            : base(message)
        { }
    }
}
