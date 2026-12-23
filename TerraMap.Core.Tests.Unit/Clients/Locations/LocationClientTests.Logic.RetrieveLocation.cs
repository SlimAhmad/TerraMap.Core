// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Locations;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.Locations
{
    public partial class LocationClientTests
    {
        [Fact]
        public async Task ShouldRetrieveLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            LocationRequest inputLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            Location returnedValue = new Filler<Location>().WithDates().Create();
            Location expectedValue = returnedValue.DeepClone();

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            Location actualValue =
                await this.locationClient.RetrieveLocationAsync(inputLocationRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken),
                    Times.Once);

            this.locationProcessingServiceMock.VerifyNoOtherCalls();
        }
    }
}
