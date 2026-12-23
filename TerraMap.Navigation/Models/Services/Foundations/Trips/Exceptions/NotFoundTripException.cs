// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions
{
    public class NotFoundTripException : Xeption
    {
        public NotFoundTripException(string message)
            : base(message)
        { }
    }
}
