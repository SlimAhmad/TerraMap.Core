// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Clients.Places.Exceptions;
using WireMock.ResponseBuilders;

namespace TerraMap.Providers.Nominatim.Tests.Acceptance.Clients.Places
{
    public sealed partial class PlaceClientTests
    {
        [Theory]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAsync(HttpStatusCode statusCode)
        {
            // given
            SetupSearchResponse(PlaceLayers, Response.Create().WithStatusCode(statusCode));
            var placeRequest = new PlaceRequest();
            placeRequest.Query = "museum";

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.terraMapClient.PlaceClient.RetrievePlacesAsync(
                    placeRequest,
                    TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<PlaceClientDependencyException>(retrievePlacesTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerIsTooSlowAsync()
        {
            // given
            SetupSearchResponse(PlaceLayers, Response.Create().WithDelay(TimeSpan.FromSeconds(8)));
            var placeRequest = new PlaceRequest();
            placeRequest.Query = "museum";

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.terraMapClient.PlaceClient.RetrievePlacesAsync(
                    placeRequest,
                    TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<PlaceClientDependencyException>(retrievePlacesTask.AsTask);
        }
    }
}
