// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.NavigationSessions.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Models.Providers.Exceptions
{
    public class ManagedNavigationProviderValidationException : Xeption, INavigationProviderValidationException
    {
        public ManagedNavigationProviderValidationException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
