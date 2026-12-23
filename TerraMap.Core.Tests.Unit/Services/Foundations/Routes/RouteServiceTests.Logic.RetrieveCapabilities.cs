// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Routes
{
    public partial class RouteServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveRouteCapabilitiesAsync()
        {
            // given
            RouteCapabilities retrievedCapabilities = CreateRouteCapabilities();
            RouteCapabilities expectedCapabilities = retrievedCapabilities.DeepClone();
            SetupCapabilities(retrievedCapabilities);

            // when
            RouteCapabilities actualCapabilities =
                await this.routeService.RetrieveRouteCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            // then
            actualCapabilities.Should().BeEquivalentTo(expectedCapabilities);
            VerifyCapabilitiesCall();
            VerifyNoOtherCalls();
        }
    }
}
