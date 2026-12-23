// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Addresses.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Addresses
{
    internal class FakeAddressProviderValidationException : Exception, IAddressProviderValidationException
    {
        public FakeAddressProviderValidationException(string message)
            : base(message)
        { }
    }
}
