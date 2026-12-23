// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Clients.Places.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.Places
{
    public sealed partial class PlaceClientTests
    {
        [Theory]
        [InlineData(HttpStatusCode.UnprocessableEntity, """{ "message": "Why" }""", typeof(RejectedPlaceException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMapboxRejectsRequestAsync(
            HttpStatusCode statusCode,
            string json,
            Type expectedExceptionType)
        {
            // given
            SetupResponse(statusCode, json);

            // when
            ValueTask<List<Place>> retrieveTask = this.terraMapClient.PlaceClient.RetrievePlacesAsync(
                CreatePlaceRequest(),
                TestContext.Current.CancellationToken);

            PlaceClientValidationException actualException =
                await Assert.ThrowsAsync<PlaceClientValidationException>(retrieveTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType(expectedExceptionType);
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfMapboxFailsAsync(HttpStatusCode statusCode)
        {
            // given
            SetupResponse(statusCode, json: "{ }");

            // when
            ValueTask<List<Place>> retrieveTask = this.terraMapClient.PlaceClient.RetrievePlacesAsync(
                CreatePlaceRequest(),
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<PlaceClientDependencyException>(retrieveTask.AsTask);
        }
    }
}
