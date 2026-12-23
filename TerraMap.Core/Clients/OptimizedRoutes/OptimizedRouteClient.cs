// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Core.Models.Clients.OptimizedRoutes.Exceptions;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;
using TerraMap.Core.Services.Foundations.OptimizedRoutes;
using Xeptions;

namespace TerraMap.Core.Clients.OptimizedRoutes
{
    internal class OptimizedRouteClient : IOptimizedRouteClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public OptimizedRouteClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<OptimizedRoute> RetrieveOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(optimizedRouteService =>
                optimizedRouteService.RetrieveOptimizedRouteAsync(optimizedRouteRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IOptimizedRouteService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IOptimizedRouteService optimizedRouteService =
                    serviceScope.ServiceProvider.GetRequiredService<IOptimizedRouteService>();

                return await returningFunction(optimizedRouteService);
            }
            catch (OptimizedRouteValidationException optimizedRouteValidationException)
            {
                throw CreateOptimizedRouteClientValidationException(
                    optimizedRouteValidationException.InnerException as Xeption);
            }
            catch (OptimizedRouteDependencyValidationException optimizedRouteDependencyValidationException)
            {
                throw CreateOptimizedRouteClientValidationException(
                    optimizedRouteDependencyValidationException.InnerException as Xeption);
            }
            catch (OptimizedRouteDependencyException optimizedRouteDependencyException)
            {
                throw CreateOptimizedRouteClientDependencyException(
                    optimizedRouteDependencyException.InnerException as Xeption);
            }
            catch (OptimizedRouteServiceException optimizedRouteServiceException)
            {
                throw CreateOptimizedRouteClientDependencyException(
                    optimizedRouteServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateOptimizedRouteClientServiceException(exception);
            }
        }

        private static OptimizedRouteClientValidationException CreateOptimizedRouteClientValidationException(
            Xeption innerException)
        {
            return new OptimizedRouteClientValidationException(
                message: "Optimized route client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static OptimizedRouteClientDependencyException CreateOptimizedRouteClientDependencyException(
            Xeption innerException)
        {
            return new OptimizedRouteClientDependencyException(
                message: "Optimized route client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static OptimizedRouteClientServiceException CreateOptimizedRouteClientServiceException(
            Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new OptimizedRouteClientServiceException(
                message: "Optimized route client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
