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
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;
using TerraMap.Core.Services.Foundations.FleetPlans;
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
            return TryCatchAsync(fleetPlanService =>
                fleetPlanService.RetrieveFleetPlanAsync(fleetPlanRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IFleetPlanService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IFleetPlanService fleetPlanService =
                    serviceScope.ServiceProvider.GetRequiredService<IFleetPlanService>();

                return await returningFunction(fleetPlanService);
            }
            catch (FleetPlanValidationException fleetPlanValidationException)
            {
                throw CreateFleetPlanClientValidationException(
                    fleetPlanValidationException.InnerException as Xeption);
            }
            catch (FleetPlanDependencyValidationException fleetPlanDependencyValidationException)
            {
                throw CreateFleetPlanClientValidationException(
                    fleetPlanDependencyValidationException.InnerException as Xeption);
            }
            catch (FleetPlanDependencyException fleetPlanDependencyException)
            {
                throw CreateFleetPlanClientDependencyException(
                    fleetPlanDependencyException.InnerException as Xeption);
            }
            catch (FleetPlanServiceException fleetPlanServiceException)
            {
                throw CreateFleetPlanClientDependencyException(
                    fleetPlanServiceException.InnerException as Xeption);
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
