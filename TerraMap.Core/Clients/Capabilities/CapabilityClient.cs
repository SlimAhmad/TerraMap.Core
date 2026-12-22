// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Core.Services.Foundations.Capabilities;

namespace TerraMap.Core.Clients.Capabilities
{
    internal class CapabilityClient : ICapabilityClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public CapabilityClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public async ValueTask<MapCapabilities> RetrieveMapCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            ICapabilityService capabilityService =
                serviceScope.ServiceProvider.GetRequiredService<ICapabilityService>();

            return await capabilityService.RetrieveMapCapabilitiesAsync(cancellationToken);
        }
    }
}
