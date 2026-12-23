// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Models.Clients.FleetPlans.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.FleetPlans.Exceptions;
using TerraMap.Core.Services.Orchestrations.FleetPlans;
using Xeptions;

namespace TerraMap.Core.Clients.FleetPlans
{
    internal class FleetPlanClient : IFleetPlanClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public FleetPlanClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(fleetPlanOrchestrationService =>
                fleetPlanOrchestrationService.RetrieveFleetPlanAsync(fleetPlanRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(
            Func<IFleetPlanOrchestrationService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IFleetPlanOrchestrationService fleetPlanOrchestrationService =
                    serviceScope.ServiceProvider.GetRequiredService<IFleetPlanOrchestrationService>();

                return await returningFunction(fleetPlanOrchestrationService);
            }
            catch (FleetPlanOrchestrationDependencyValidationException
                fleetPlanOrchestrationDependencyValidationException)
            {
                throw CreateFleetPlanClientValidationException(
                    fleetPlanOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (FleetPlanOrchestrationDependencyException fleetPlanOrchestrationDependencyException)
            {
                throw CreateFleetPlanClientDependencyException(
                    fleetPlanOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (FleetPlanOrchestrationServiceException fleetPlanOrchestrationServiceException)
            {
                throw CreateFleetPlanClientDependencyException(
                    fleetPlanOrchestrationServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateFleetPlanClientServiceException(exception);
            }
        }

        private static FleetPlanClientValidationException CreateFleetPlanClientValidationException(
            Xeption innerException)
        {
            return new FleetPlanClientValidationException(
                message: "Fleet plan client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static FleetPlanClientDependencyException CreateFleetPlanClientDependencyException(
            Xeption innerException)
        {
            return new FleetPlanClientDependencyException(
                message: "Fleet plan client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static FleetPlanClientServiceException CreateFleetPlanClientServiceException(Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new FleetPlanClientServiceException(
                message: "Fleet plan client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
