// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions
{
    public class NotSupportedRouteException : Xeption
    {
        public NotSupportedRouteException(string message)
            : base(message)
        { }
    }
}
