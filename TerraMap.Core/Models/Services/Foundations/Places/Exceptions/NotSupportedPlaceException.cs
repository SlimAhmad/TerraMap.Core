// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Places.Exceptions
{
    public class NotSupportedPlaceException : Xeption
    {
        public NotSupportedPlaceException(string message)
            : base(message)
        { }
    }
}
