// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Rendering.Mapbox.Models.Renderers.Exceptions;
using TerraMap.Rendering.Mapbox.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.Mapbox.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Mapbox
{
    public abstract partial class MapboxMapRenderer
    {
        private static async ValueTask TryCatch(Func<ValueTask> function)
        {
            await TryCatch(async () =>
            {
                await function();

                return true;
            });
        }

        private static async ValueTask<T> TryCatch<T>(Func<ValueTask<T>> function)
        {
            try
            {
                return await function();
            }
            catch (MapOrchestrationDependencyValidationException mapOrchestrationDependencyValidationException)
            {
                throw new MapboxMapRendererValidationException(
                    message: "Mapbox map renderer validation error occurred, fix the errors and try again.",
                    innerException: mapOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (MapOrchestrationDependencyException mapOrchestrationDependencyException)
                when (mapOrchestrationDependencyException.InnerException is DisconnectedSceneException)
            {
                throw new MapboxMapRendererConnectionException(
                    message: "Mapbox map renderer connection error occurred, connect to the internet and try again.",
                    innerException: mapOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (MapOrchestrationDependencyException mapOrchestrationDependencyException)
            {
                throw new MapboxMapRendererDependencyException(
                    message: "Mapbox map renderer dependency error occurred, contact support.",
                    innerException: mapOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (MapOrchestrationServiceException mapOrchestrationServiceException)
            {
                throw new MapboxMapRendererServiceException(
                    message: "Mapbox map renderer service error occurred, contact support.",
                    innerException: mapOrchestrationServiceException.InnerException as Xeption);
            }
        }
    }
}
