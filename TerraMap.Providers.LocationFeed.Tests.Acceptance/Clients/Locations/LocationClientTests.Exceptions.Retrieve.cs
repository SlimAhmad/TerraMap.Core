// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Clients.Locations.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Locations.Exceptions;

namespace TerraMap.Providers.LocationFeed.Tests.Acceptance.Clients.Locations
{
    public sealed partial class LocationClientTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfNoLocationIsKnownAsync()
        {
            // when
            ValueTask<Location> retrieveLocationTask =
                this.terraMapClient.LocationClient.RetrieveLocationAsync(
                    new LocationRequest(),
                    TestContext.Current.CancellationToken);

            LocationClientValidationException actualException =
                await Assert.ThrowsAsync<LocationClientValidationException>(retrieveLocationTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<NotFoundLocationException>();
        }

        [Fact]
        public async Task ShouldStopWaitingForLocationIfCancellationIsRequestedAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            var locationRequest = new LocationRequest();
            locationRequest.RecordedAfter = DateTimeOffset.UtcNow;

            // when
            ValueTask<Location> retrieveLocationTask =
                this.terraMapClient.LocationClient.RetrieveLocationAsync(
                    locationRequest,
                    cancellationTokenSource.Token);

            await cancellationTokenSource.CancelAsync();

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(retrieveLocationTask.AsTask);
        }
    }
}
