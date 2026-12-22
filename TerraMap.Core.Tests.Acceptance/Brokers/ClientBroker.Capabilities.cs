// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Core.Tests.Acceptance.Brokers
{
    public partial class ClientBroker
    {
        public async ValueTask<MapCapabilities> RetrieveMapCapabilitiesAsync(
            CancellationToken cancellationToken)
        {
            return await this.terraMapClient.CapabilityClient
                .RetrieveMapCapabilitiesAsync(cancellationToken);
        }
    }
}
