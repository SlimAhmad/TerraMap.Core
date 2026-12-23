// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Routes.Exceptions
{
    internal class RouteDependencyValidationException : Xeption
    {
        public RouteDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
