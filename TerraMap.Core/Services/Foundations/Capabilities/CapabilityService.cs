// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Brokers.Capabilities;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Core.Services.Foundations.Capabilities
{
    internal partial class CapabilityService : ICapabilityService
    {
        private readonly ICapabilityBroker capabilityBroker;
        private readonly ILoggingBroker loggingBroker;

        public CapabilityService(ICapabilityBroker capabilityBroker, ILoggingBroker loggingBroker)
        {
            this.capabilityBroker = capabilityBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<MapCapabilities> RetrieveMapCapabilitiesAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.capabilityBroker.GetMapCapabilitiesAsync(cancellationToken);
        }, cancellationToken);
    }
}
