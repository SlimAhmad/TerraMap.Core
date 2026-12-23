// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaceSuggestions;
using Xeptions;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Suggests places from Mapbox while someone is typing. It works through Mapbox's mobile search
    /// SDK, so a platform package such as TerraMap.Providers.Mapbox.Android creates it. Mapbox's
    /// terms forbid storing the results.
    /// </summary>
    public sealed class MapboxPlaceSuggestionProvider : IPlaceSuggestionProvider
    {
        private readonly IMapboxPlaceSuggestionService mapboxPlaceSuggestionService;

        internal MapboxPlaceSuggestionProvider(
            MapboxConfiguration mapboxConfiguration,
            IMapboxSuggestionBroker mapboxSuggestionBroker)
        {
            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxPlaceSuggestionService = new MapboxPlaceSuggestionService(
                mapboxSuggestionBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = "Mapbox";
            Capabilities = CreateCapabilities(mapboxConfiguration);
        }

        internal MapboxPlaceSuggestionProvider(IMapboxPlaceSuggestionService mapboxPlaceSuggestionService) =>
            this.mapboxPlaceSuggestionService = mapboxPlaceSuggestionService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public PlaceSuggestionCapabilities Capabilities { get; }

        /// <inheritdoc />
        public ValueTask<List<PlaceSuggestion>> GetPlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.mapboxPlaceSuggestionService.RetrievePlaceSuggestionsAsync(
                    placeSuggestionRequest,
                    cancellationToken));
        }

        /// <inheritdoc />
        public ValueTask<Place> GetPlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.mapboxPlaceSuggestionService.RetrievePlaceAsync(placeSuggestion, cancellationToken));
        }

        private static PlaceSuggestionCapabilities CreateCapabilities(MapboxConfiguration mapboxConfiguration)
        {
            return new PlaceSuggestionCapabilities
            {
                IsCenterSupported = true,
                IsBoundsSupported = true,
                MaximumResultCount = 10,
                Attribution = mapboxConfiguration.Attribution
            };
        }

        private static async ValueTask<T> TryCatch<T>(Func<ValueTask<T>> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (MapboxPlaceSuggestionValidationException mapboxPlaceSuggestionValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxPlaceSuggestionValidationException.InnerException as Xeption);
            }
            catch (MapboxPlaceSuggestionDependencyValidationException
                mapboxPlaceSuggestionDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxPlaceSuggestionDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxPlaceSuggestionDependencyException mapboxPlaceSuggestionDependencyException)
            {
                throw CreateProviderDependencyException(
                    mapboxPlaceSuggestionDependencyException.InnerException as Xeption);
            }
            catch (MapboxPlaceSuggestionServiceException mapboxPlaceSuggestionServiceException)
            {
                throw CreateProviderServiceException(
                    mapboxPlaceSuggestionServiceException.InnerException as Xeption);
            }
        }

        private static MapboxPlaceSuggestionProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new MapboxPlaceSuggestionProviderValidationException(
                message: "Mapbox place suggestion provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxPlaceSuggestionProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new MapboxPlaceSuggestionProviderDependencyException(
                message: "Mapbox place suggestion provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxPlaceSuggestionProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new MapboxPlaceSuggestionProviderServiceException(
                message: "Mapbox place suggestion provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
