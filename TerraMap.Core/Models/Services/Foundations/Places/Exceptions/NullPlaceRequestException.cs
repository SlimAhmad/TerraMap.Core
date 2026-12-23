// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Places.Exceptions
{
    public class NullPlaceRequestException : Xeption
    {
        public NullPlaceRequestException(string message)
            : base(message)
        { }
    }
}
