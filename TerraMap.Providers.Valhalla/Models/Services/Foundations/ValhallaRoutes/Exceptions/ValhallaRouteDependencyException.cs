// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions
{
    internal class ValhallaRouteDependencyException : Xeption
    {
        public ValhallaRouteDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
