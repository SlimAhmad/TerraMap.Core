// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Addresses.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Addresses
{
    internal class FakeAddressProviderDependencyException : Exception, IAddressProviderDependencyException
    {
        public FakeAddressProviderDependencyException(string message)
            : base(message)
        { }
    }
}
