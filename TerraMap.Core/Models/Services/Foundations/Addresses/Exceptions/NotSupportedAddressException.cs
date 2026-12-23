// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions
{
    public class NotSupportedAddressException : Xeption
    {
        public NotSupportedAddressException(string message)
            : base(message)
        { }
    }
}
