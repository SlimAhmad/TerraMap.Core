// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Blazor.Models.Renderers.Exceptions;
using TerraMap.Blazor.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Blazor
{
    public abstract partial class WebMapRenderer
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
                throw new WebMapRendererValidationException(
                    message: "Web map renderer validation error occurred, fix the errors and try again.",
                    innerException: mapOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (MapOrchestrationDependencyException mapOrchestrationDependencyException)
            {
                throw new WebMapRendererDependencyException(
                    message: "Web map renderer dependency error occurred, contact support.",
                    innerException: mapOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (MapOrchestrationServiceException mapOrchestrationServiceException)
            {
                throw new WebMapRendererServiceException(
                    message: "Web map renderer service error occurred, contact support.",
                    innerException: mapOrchestrationServiceException.InnerException as Xeption);
            }
        }
    }
}
