// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Tiles.Exceptions;

namespace TerraMap.Core.Tests.Acceptance.Providers
{
    internal class HttpTileProviderValidationException : Exception, ITileProviderValidationException
    {
        public HttpTileProviderValidationException(string message)
            : base(message)
        { }
    }
}
