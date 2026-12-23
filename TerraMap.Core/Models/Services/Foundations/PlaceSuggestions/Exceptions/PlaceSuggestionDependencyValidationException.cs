// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions
{
    internal class PlaceSuggestionDependencyValidationException : Xeption
    {
        public PlaceSuggestionDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
