// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Locations.Exceptions
{
    public class NotFoundLocationException : Xeption
    {
        public NotFoundLocationException(string message)
            : base(message)
        { }
    }
}
