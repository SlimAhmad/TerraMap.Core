// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Models.Clients.Places.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.Places.Exceptions;
using TerraMap.Core.Services.Orchestrations.Places;
using Xeptions;

namespace TerraMap.Core.Clients.Places
{
    internal class PlaceClient : IPlaceClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public PlaceClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<Place>> RetrievePlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(placeOrchestrationService =>
                placeOrchestrationService.RetrievePlacesAsync(placeRequest, cancellationToken));
        }

        public ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(placeOrchestrationService =>
                placeOrchestrationService.RetrieveAddressesAsync(addressRequest, cancellationToken));
        }

        public ValueTask<List<Place>> RetrievePlacesOrAddressesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(placeOrchestrationService =>
                placeOrchestrationService.RetrievePlacesOrAddressesAsync(placeRequest, cancellationToken));
        }

        public ValueTask<List<PlaceSuggestion>> RetrievePlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(placeOrchestrationService =>
                placeOrchestrationService.RetrievePlaceSuggestionsAsync(placeSuggestionRequest, cancellationToken));
        }

        public ValueTask<Place> RetrievePlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(placeOrchestrationService =>
                placeOrchestrationService.RetrievePlaceAsync(placeSuggestion, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IPlaceOrchestrationService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IPlaceOrchestrationService placeOrchestrationService =
                    serviceScope.ServiceProvider.GetRequiredService<IPlaceOrchestrationService>();

                return await returningFunction(placeOrchestrationService);
            }
            catch (PlaceOrchestrationDependencyValidationException placeOrchestrationDependencyValidationException)
            {
                throw CreatePlaceClientValidationException(
                    placeOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (PlaceOrchestrationDependencyException placeOrchestrationDependencyException)
            {
                throw CreatePlaceClientDependencyException(
                    placeOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (PlaceOrchestrationServiceException placeOrchestrationServiceException)
            {
                throw CreatePlaceClientDependencyException(
                    placeOrchestrationServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreatePlaceClientServiceException(exception);
            }
        }

        private static PlaceClientValidationException CreatePlaceClientValidationException(
            Xeption innerException)
        {
            return new PlaceClientValidationException(
                message: "Place client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static PlaceClientDependencyException CreatePlaceClientDependencyException(
            Xeption innerException)
        {
            return new PlaceClientDependencyException(
                message: "Place client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static PlaceClientServiceException CreatePlaceClientServiceException(Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new PlaceClientServiceException(
                message: "Place client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
