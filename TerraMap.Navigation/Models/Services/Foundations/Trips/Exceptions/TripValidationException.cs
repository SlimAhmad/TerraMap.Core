// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions
{
    internal class TripValidationException : Xeption
    {
        public TripValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
