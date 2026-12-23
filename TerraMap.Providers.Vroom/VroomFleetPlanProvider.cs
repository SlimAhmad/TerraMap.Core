// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Providers.Vroom.Brokers.Loggings;
using TerraMap.Providers.Vroom.Brokers.Vrooms;
using TerraMap.Providers.Vroom.Models.Configurations;
using TerraMap.Providers.Vroom.Models.Providers.Exceptions;
using TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions;
using TerraMap.Providers.Vroom.Services.Foundations.VroomFleetPlans;
using Xeptions;

namespace TerraMap.Providers.Vroom
{
    /// <summary>
    /// Plans which vehicle does which jobs with a VROOM server that the app chooses.
    /// </summary>
    public sealed class VroomFleetPlanProvider : IFleetPlanProvider, IDisposable
    {
        private readonly VroomBroker vroomBroker;
        private readonly IVroomFleetPlanService vroomFleetPlanService;

        /// <summary>
        /// Initializes a new instance of the <see cref="VroomFleetPlanProvider"/> class.
        /// </summary>
        /// <param name="vroomConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="vroomConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public VroomFleetPlanProvider(VroomConfiguration vroomConfiguration)
        {
            ArgumentNullException.ThrowIfNull(vroomConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(vroomConfiguration.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(vroomConfiguration.ServerUrl);
            ArgumentException.ThrowIfNullOrWhiteSpace(vroomConfiguration.UserAgent);

            if (vroomConfiguration.ProfileNames is not { Count: > 0 })
            {
                throw new ArgumentException(
                    message: "At least one profile name is required.",
                    paramName: nameof(vroomConfiguration));
            }

            ILoggerFactory loggerFactory =
                vroomConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.vroomBroker = new VroomBroker(vroomConfiguration);

            this.vroomFleetPlanService = new VroomFleetPlanService(
                this.vroomBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = vroomConfiguration.Name;
            Capabilities = CreateCapabilities(vroomConfiguration);
        }

        internal VroomFleetPlanProvider(IVroomFleetPlanService vroomFleetPlanService) =>
            this.vroomFleetPlanService = vroomFleetPlanService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public FleetPlanCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<FleetPlan> GetFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    fleetPlanRequest,
                    cancellationToken);
            }
            catch (VroomFleetPlanValidationException vroomFleetPlanValidationException)
            {
                throw CreateProviderValidationException(
                    vroomFleetPlanValidationException.InnerException as Xeption);
            }
            catch (VroomFleetPlanDependencyValidationException
                vroomFleetPlanDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    vroomFleetPlanDependencyValidationException.InnerException as Xeption);
            }
            catch (VroomFleetPlanDependencyException vroomFleetPlanDependencyException)
            {
                throw CreateProviderDependencyException(
                    vroomFleetPlanDependencyException.InnerException as Xeption);
            }
            catch (VroomFleetPlanServiceException vroomFleetPlanServiceException)
            {
                throw CreateProviderServiceException(
                    vroomFleetPlanServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.vroomBroker?.Dispose();

        private static FleetPlanCapabilities CreateCapabilities(VroomConfiguration vroomConfiguration)
        {
            return new FleetPlanCapabilities
            {
                Profiles = [.. vroomConfiguration.ProfileNames.Keys],
                MaximumVehicleCount = vroomConfiguration.MaximumVehicleCount,
                MaximumJobCount = vroomConfiguration.MaximumJobCount,
                IsBreaksSupported = true,
                IsRouteMatricesSupported = true,
                Attribution = vroomConfiguration.Attribution
            };
        }

        private static VroomFleetPlanProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new VroomFleetPlanProviderValidationException(
                message: "VROOM fleet plan provider validation error occurred, " +
                    "fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static VroomFleetPlanProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new VroomFleetPlanProviderDependencyException(
                message: "VROOM fleet plan provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static VroomFleetPlanProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new VroomFleetPlanProviderServiceException(
                message: "VROOM fleet plan provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
