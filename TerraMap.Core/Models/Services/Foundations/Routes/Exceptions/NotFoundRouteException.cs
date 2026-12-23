// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Routes.Exceptions
{
    public class NotFoundRouteException : Xeption
    {
        public NotFoundRouteException(string message)
            : base(message)
        { }
    }
}
