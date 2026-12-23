// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.RouteMatrices;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.RouteMatrices
{
    public partial class RouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveRouteMatrixCapabilitiesAsync()
        {
            // given
            RouteMatrixCapabilities retrievedCapabilities = CreateRouteMatrixCapabilities();
            RouteMatrixCapabilities expectedCapabilities = retrievedCapabilities.DeepClone();
            SetupCapabilities(retrievedCapabilities);

            // when
            RouteMatrixCapabilities actualCapabilities =
                await this.routeMatrixService.RetrieveRouteMatrixCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            // then
            actualCapabilities.Should().BeEquivalentTo(expectedCapabilities);
            VerifyCapabilitiesCall();
            VerifyNoOtherCalls();
        }
    }
}
