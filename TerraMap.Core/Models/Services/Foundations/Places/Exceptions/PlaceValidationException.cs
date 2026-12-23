// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Places.Exceptions
{
    internal class PlaceValidationException : Xeption
    {
        public PlaceValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
