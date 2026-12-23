// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions;
using TerraMap.Core.Services.Coordinations.NavigationSessions;
using Xeptions;

namespace TerraMap.Core.Clients.NavigationSessions
{
    internal class NavigationClient : INavigationClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public NavigationClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<Route> RetrieveNavigationRouteAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.RetrieveNavigationRouteAsync(navigationRequest, cancellationToken));
        }

        public ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.StartNavigationSessionAsync(navigationRequest, cancellationToken));
        }

        public ValueTask<NavigationSession> StartNavigationSessionToPlaceAsync(
            PlaceRequest placeRequest,
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.StartNavigationSessionToPlaceAsync(
                    placeRequest,
                    navigationRequest,
                    cancellationToken));
        }

        public ValueTask<NavigationProgress> RetrieveNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.RetrieveNavigationProgressAsync(navigationSessionId, cancellationToken));
        }

        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.StopNavigationSessionAsync(navigationSessionId, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(
            Func<INavigationCoordinationService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                INavigationCoordinationService navigationCoordinationService =
                    serviceScope.ServiceProvider.GetRequiredService<INavigationCoordinationService>();

                return await returningFunction(navigationCoordinationService);
            }
            catch (NavigationCoordinationValidationException navigationCoordinationValidationException)
            {
                throw CreateNavigationClientValidationException(
                    navigationCoordinationValidationException.InnerException as Xeption);
            }
            catch (NavigationCoordinationDependencyValidationException
                navigationCoordinationDependencyValidationException)
            {
                throw CreateNavigationClientValidationException(
                    navigationCoordinationDependencyValidationException.InnerException as Xeption);
            }
            catch (NavigationCoordinationDependencyException navigationCoordinationDependencyException)
            {
                throw CreateNavigationClientDependencyException(
                    navigationCoordinationDependencyException.InnerException as Xeption);
            }
            catch (NavigationCoordinationServiceException navigationCoordinationServiceException)
            {
                throw CreateNavigationClientDependencyException(
                    navigationCoordinationServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateNavigationClientServiceException(exception);
            }
        }

        private static NavigationClientValidationException CreateNavigationClientValidationException(
            Xeption innerException)
        {
            return new NavigationClientValidationException(
                message: "Navigation client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static NavigationClientDependencyException CreateNavigationClientDependencyException(
            Xeption innerException)
        {
            return new NavigationClientDependencyException(
                message: "Navigation client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static NavigationClientServiceException CreateNavigationClientServiceException(Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new NavigationClientServiceException(
                message: "Navigation client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
