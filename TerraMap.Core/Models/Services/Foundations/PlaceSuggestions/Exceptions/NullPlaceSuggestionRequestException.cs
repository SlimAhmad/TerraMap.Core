// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions
{
    public class NullPlaceSuggestionRequestException : Xeption
    {
        public NullPlaceSuggestionRequestException(string message)
            : base(message)
        { }
    }
}
