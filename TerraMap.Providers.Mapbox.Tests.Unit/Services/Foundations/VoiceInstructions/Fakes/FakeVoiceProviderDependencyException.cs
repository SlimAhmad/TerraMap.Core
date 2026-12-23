// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.VoiceInstructions.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.VoiceInstructions
{
    internal class FakeVoiceProviderDependencyException : Exception, IVoiceProviderDependencyException
    {
        public FakeVoiceProviderDependencyException(string message)
            : base(message)
        { }
    }
}
