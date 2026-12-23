// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Navigation.Brokers.DateTimes;
using TerraMap.Navigation.Brokers.Geometries;
using TerraMap.Navigation.Brokers.Locations;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Brokers.Routes;
using TerraMap.Navigation.Brokers.TripStorages;
using TerraMap.Navigation.Brokers.Voices;
using TerraMap.Navigation.Models.Configurations;
using TerraMap.Navigation.Models.Providers.Exceptions;
using TerraMap.Navigation.Models.Services.Coordinations.Trips.Exceptions;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Services.Coordinations.Trips;
using TerraMap.Navigation.Services.Foundations.Locations;
using TerraMap.Navigation.Services.Foundations.Routes;
using TerraMap.Navigation.Services.Foundations.Trips;
using TerraMap.Navigation.Services.Foundations.VoiceInstructions;
using TerraMap.Navigation.Services.Orchestrations.TripGuidances;
using TerraMap.Navigation.Services.Orchestrations.TripPlannings;
using TerraMap.Navigation.Services.Processings.Locations;
using TerraMap.Navigation.Services.Processings.Routes;
using TerraMap.Navigation.Services.Processings.Trips;
using TerraMap.Navigation.Services.Processings.VoiceInstructions;
using Xeptions;

namespace TerraMap.Navigation
{
    /// <summary>
    /// Provides turn-by-turn navigation that is worked out on the device, from the routes and
    /// locations of the providers in its configuration. Trips are only kept in memory.
    /// </summary>
    public sealed class ManagedNavigationProvider : INavigationProvider
    {
        private readonly NavigationConfiguration navigationConfiguration;
        private readonly ITripCoordinationService tripCoordinationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedNavigationProvider"/> class.
        /// </summary>
        /// <param name="navigationConfiguration">The providers and settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="navigationConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the route or location provider is missing, or when a setting is out of range.
        /// </exception>
        public ManagedNavigationProvider(NavigationConfiguration navigationConfiguration)
            : this(navigationConfiguration, CreateTripCoordinationService(navigationConfiguration))
        { }

        internal ManagedNavigationProvider(
            NavigationConfiguration navigationConfiguration,
            ITripCoordinationService tripCoordinationService)
        {
            this.navigationConfiguration = navigationConfiguration;
            this.tripCoordinationService = tripCoordinationService;

            Capabilities = new NavigationCapabilities
            {
                Profiles = navigationConfiguration.RouteProvider.Capabilities.Profiles,
                IsVoiceSupported = navigationConfiguration.VoiceProvider is not null,
                Attribution = navigationConfiguration.RouteProvider.Capabilities.Attribution
            };
        }

        /// <inheritdoc />
        public string Name => "TerraMap";

        /// <inheritdoc />
        public NavigationCapabilities Capabilities { get; }

        /// <inheritdoc />
        public ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            var trip = new Trip
            {
                Request = navigationRequest,
                Settings = MapToTripSettings(this.navigationConfiguration)
            };

            Trip startedTrip =
                await this.tripCoordinationService.StartTripAsync(trip, cancellationToken);

            return MapToNavigationSession(startedTrip);
        });

        /// <inheritdoc />
        public ValueTask<NavigationProgress> GetNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            Trip trip = await this.tripCoordinationService.AdvanceTripByIdAsync(
                navigationSessionId,
                cancellationToken);

            return MapToNavigationProgress(trip);
        });

        /// <inheritdoc />
        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            Trip trip = await this.tripCoordinationService.StopTripByIdAsync(
                navigationSessionId,
                cancellationToken);

            return MapToNavigationSession(trip);
        });

        private static TripCoordinationService CreateTripCoordinationService(
            NavigationConfiguration navigationConfiguration)
        {
            ValidateConfiguration(navigationConfiguration);

            ILoggerFactory loggerFactory =
                navigationConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            var loggingBroker = new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>());

            IVoiceBroker voiceBroker = navigationConfiguration.VoiceProvider is null
                ? new SilentVoiceBroker()
                : new VoiceBroker(navigationConfiguration.VoiceProvider);

            var routeProcessingService = new RouteProcessingService(
                new RouteService(new RouteBroker(navigationConfiguration.RouteProvider), loggingBroker),
                loggingBroker);

            var locationProcessingService = new LocationProcessingService(
                new LocationService(
                    new LocationBroker(navigationConfiguration.LocationProvider),
                    loggingBroker),
                loggingBroker);

            var voiceInstructionProcessingService = new VoiceInstructionProcessingService(
                new VoiceInstructionService(voiceBroker, loggingBroker),
                loggingBroker);

            var tripProcessingService = new TripProcessingService(
                new TripService(new TripStorageBroker(), loggingBroker),
                new GeometryBroker(),
                new DateTimeBroker(),
                loggingBroker);

            return new TripCoordinationService(
                new TripGuidanceOrchestrationService(
                    locationProcessingService,
                    tripProcessingService,
                    voiceInstructionProcessingService,
                    loggingBroker),
                new TripPlanningOrchestrationService(
                    routeProcessingService,
                    tripProcessingService,
                    loggingBroker),
                loggingBroker);
        }

        private static void ValidateConfiguration(NavigationConfiguration navigationConfiguration)
        {
            ArgumentNullException.ThrowIfNull(navigationConfiguration);

            ThrowIfInvalid(
                isInvalid: navigationConfiguration.RouteProvider is null
                    || navigationConfiguration.LocationProvider is null,
                message: "A route provider and a location provider are required.");

            ThrowIfInvalid(
                isInvalid: navigationConfiguration.MaximumRouteDistanceInMeters is not > 0
                    || navigationConfiguration.OffRouteLocationCount < 1
                    || navigationConfiguration.ArrivalDistanceInMeters is not > 0,
                message: "Distances and the location count must be more than zero.");

            ThrowIfInvalid(
                isInvalid: navigationConfiguration.InstructionDistancesInMeters is not { Count: > 0 }
                    || navigationConfiguration.InstructionDistancesInMeters.Exists(
                        distance => distance is not > 0),
                message: "At least one instruction distance is required, and each must be more than zero.");
        }

        private static void ThrowIfInvalid(bool isInvalid, string message)
        {
            if (isInvalid)
            {
                throw new ArgumentException(message, paramName: "navigationConfiguration");
            }
        }

        private static TripSettings MapToTripSettings(NavigationConfiguration navigationConfiguration)
        {
            return new TripSettings
            {
                MaximumRouteDistanceInMeters = navigationConfiguration.MaximumRouteDistanceInMeters,
                OffRouteLocationCount = navigationConfiguration.OffRouteLocationCount,
                ArrivalDistanceInMeters = navigationConfiguration.ArrivalDistanceInMeters,
                InstructionDistancesInMeters = [.. navigationConfiguration.InstructionDistancesInMeters]
            };
        }

        private static NavigationSession MapToNavigationSession(Trip trip)
        {
            return new NavigationSession
            {
                Id = trip.Id,
                Request = trip.Request,
                Route = trip.Route,
                StartedDate = trip.StartedDate
            };
        }

        private static NavigationProgress MapToNavigationProgress(Trip trip)
        {
            return new NavigationProgress
            {
                NavigationSessionId = trip.Id,
                Status = trip.Status,
                Route = trip.Route,
                Location = trip.Location,
                RouteCoordinate = trip.RouteCoordinate,
                CurrentStep = trip.CurrentStep,
                NextStep = trip.NextStep,
                DistanceToNextStepInMeters = trip.DistanceToNextStepInMeters,
                RemainingDistanceInMeters = trip.RemainingDistanceInMeters,
                RemainingDuration = trip.RemainingDuration
            };
        }

        private static async ValueTask<T> TryCatch<T>(Func<ValueTask<T>> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (TripCoordinationDependencyValidationException tripCoordinationDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    tripCoordinationDependencyValidationException.InnerException as Xeption);
            }
            catch (TripCoordinationDependencyException tripCoordinationDependencyException)
            {
                throw CreateProviderDependencyException(tripCoordinationDependencyException.InnerException as Xeption);
            }
            catch (TripCoordinationServiceException tripCoordinationServiceException)
            {
                throw CreateProviderServiceException(tripCoordinationServiceException.InnerException as Xeption);
            }
        }

        private static ManagedNavigationProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new ManagedNavigationProviderValidationException(
                message: "Managed navigation provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static ManagedNavigationProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new ManagedNavigationProviderDependencyException(
                message: "Managed navigation provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static ManagedNavigationProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new ManagedNavigationProviderServiceException(
                message: "Managed navigation provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
