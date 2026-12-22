// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Core.Services.Foundations.Capabilities
{
    internal interface ICapabilityService
    {
        ValueTask<MapCapabilities> RetrieveMapCapabilitiesAsync(CancellationToken cancellationToken = default);
    }
}
