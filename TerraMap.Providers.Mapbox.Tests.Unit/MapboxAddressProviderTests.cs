// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Addresses.Exceptions;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxAddresses.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxAddresses;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxAddressProviderTests
    {
        private readonly Mock<IMapboxAddressService> mapboxAddressServiceMock;
        private readonly MapboxAddressProvider mapboxAddressProvider;

        public MapboxAddressProviderTests()
        {
            this.mapboxAddressServiceMock = new Mock<IMapboxAddressService>();
            this.mapboxAddressProvider = new MapboxAddressProvider(this.mapboxAddressServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new MapboxAddressValidationException(GetRandomString(), innerException),
                    typeof(IAddressProviderValidationException)
                },
                {
                    new MapboxAddressDependencyValidationException(GetRandomString(), innerException),
                    typeof(IAddressProviderValidationException)
                },
                {
                    new MapboxAddressDependencyException(GetRandomString(), innerException),
                    typeof(IAddressProviderDependencyException)
                },
                {
                    new MapboxAddressServiceException(GetRandomString(), innerException),
                    typeof(IAddressProviderServiceException)
                }
            };
        }

        [Fact]
        public async Task ShouldGetAddressesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            AddressRequest inputAddressRequest = new Filler<AddressRequest>().Create();
            List<Address> returnedValue = new Filler<Address>().Create(count: 3).ToList();
            List<Address> expectedValue = returnedValue.DeepClone();

            this.mapboxAddressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(inputAddressRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Address> actualValue =
                await this.mapboxAddressProvider.GetAddressesAsync(inputAddressRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxAddressServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(inputAddressRequest, cancellationToken),
                    Times.Once);

            this.mapboxAddressServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            AddressRequest someAddressRequest = new Filler<AddressRequest>().Create();

            this.mapboxAddressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Address>> getAddressesTask =
                this.mapboxAddressProvider.GetAddressesAsync(someAddressRequest, TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getAddressesTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public void ShouldDescribeWhatMapboxSupports()
        {
            // given
            var mapboxConfiguration = new MapboxConfiguration();
            mapboxConfiguration.AccessToken = "pk.test";

            var expectedAddressCapabilities = new AddressCapabilities
            {
                IsCoordinateSupported = true,
                IsBoundsSupported = true,
                IsCountryCodesSupported = true,
                MaximumResultCount = 10,
                Attribution = "© Mapbox © OpenStreetMap"
            };

            // when
            using var mapboxAddressProvider = new MapboxAddressProvider(mapboxConfiguration);

            // then
            mapboxAddressProvider.Name.Should().Be("Mapbox");
            mapboxAddressProvider.Capabilities.Should().BeEquivalentTo(expectedAddressCapabilities);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        [InlineData("sk.secret")]
        public void ShouldThrowArgumentExceptionOnCreateIfAccessTokenIsInvalid(string invalidAccessToken)
        {
            // given
            var mapboxConfiguration = new MapboxConfiguration();
            mapboxConfiguration.AccessToken = invalidAccessToken;

            // when
            Action createAction = () => new MapboxAddressProvider(mapboxConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
