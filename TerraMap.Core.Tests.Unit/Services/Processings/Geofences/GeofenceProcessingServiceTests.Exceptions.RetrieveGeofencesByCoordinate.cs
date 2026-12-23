// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Services.Processings.Geofences.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Geofences
{
    public partial class GeofenceProcessingServiceTests
    {
        [Fact]
        public async Task
            ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveByCoordinateAsync()
        {
            // given
            List<Geofence> someGeofences = CreateRandomGeofences();
            Coordinate someCoordinate = CreateRandomCoordinate();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByCoordinateTask =
                this.geofenceProcessingService.RetrieveGeofencesByCoordinateAsync(
                    someGeofences,
                    someCoordinate,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveGeofencesByCoordinateTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
