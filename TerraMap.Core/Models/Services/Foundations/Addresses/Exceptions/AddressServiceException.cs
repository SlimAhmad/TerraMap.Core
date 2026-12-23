// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions
{
    internal class AddressServiceException : Xeption
    {
        public AddressServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
