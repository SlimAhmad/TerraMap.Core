// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions
{
    public class InvalidTripProcessingException : Xeption
    {
        public InvalidTripProcessingException(string message)
            : base(message)
        { }
    }
}
