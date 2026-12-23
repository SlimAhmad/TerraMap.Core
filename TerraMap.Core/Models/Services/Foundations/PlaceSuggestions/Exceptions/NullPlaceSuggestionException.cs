// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions
{
    public class NullPlaceSuggestionException : Xeption
    {
        public NullPlaceSuggestionException(string message)
            : base(message)
        { }
    }
}
