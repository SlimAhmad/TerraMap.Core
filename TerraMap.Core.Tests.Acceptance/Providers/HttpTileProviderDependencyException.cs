// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Tiles.Exceptions;

namespace TerraMap.Core.Tests.Acceptance.Providers
{
    internal class HttpTileProviderDependencyException : Exception, ITileProviderDependencyException
    {
        public HttpTileProviderDependencyException(string message)
            : base(message)
        { }
    }
}
