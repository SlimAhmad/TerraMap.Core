// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Core.Models.Clients.Capabilities.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Core.Models.Services.Foundations.Capabilities.Exceptions;
using TerraMap.Core.Services.Foundations.Capabilities;
using Xeptions;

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
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                ICapabilityService capabilityService =
                    serviceScope.ServiceProvider.GetRequiredService<ICapabilityService>();

                return await capabilityService.RetrieveMapCapabilitiesAsync(cancellationToken);
            }
            catch (CapabilityDependencyException capabilityDependencyException)
            {
                throw CreateCapabilityClientDependencyException(
                    capabilityDependencyException.InnerException as Xeption);
            }
            catch (CapabilityServiceException capabilityServiceException)
            {
                throw CreateCapabilityClientDependencyException(
                    capabilityServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateCapabilityClientServiceException(exception);
            }
        }

        private static CapabilityClientDependencyException CreateCapabilityClientDependencyException(
            Xeption innerException)
        {
            return new CapabilityClientDependencyException(
                message: "Capability client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static CapabilityClientServiceException CreateCapabilityClientServiceException(
            Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new CapabilityClientServiceException(
                message: "Capability client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
