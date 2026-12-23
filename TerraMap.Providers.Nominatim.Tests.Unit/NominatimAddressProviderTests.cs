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
using TerraMap.Providers.Nominatim.Models.Configurations;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions;
using TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Tests.Unit
{
    public class NominatimAddressProviderTests
    {
        private readonly Mock<INominatimAddressService> nominatimAddressServiceMock;
        private readonly NominatimAddressProvider nominatimAddressProvider;

        public NominatimAddressProviderTests()
        {
            this.nominatimAddressServiceMock = new Mock<INominatimAddressService>();
            this.nominatimAddressProvider = new NominatimAddressProvider(this.nominatimAddressServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new NominatimAddressValidationException(GetRandomString(), innerException),
                    typeof(IAddressProviderValidationException)
                },
                {
                    new NominatimAddressDependencyValidationException(GetRandomString(), innerException),
                    typeof(IAddressProviderValidationException)
                },
                {
                    new NominatimAddressDependencyException(GetRandomString(), innerException),
                    typeof(IAddressProviderDependencyException)
                },
                {
                    new NominatimAddressServiceException(GetRandomString(), innerException),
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

            this.nominatimAddressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(inputAddressRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Address> actualValue =
                await this.nominatimAddressProvider.GetAddressesAsync(inputAddressRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.nominatimAddressServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(inputAddressRequest, cancellationToken),
                    Times.Once);

            this.nominatimAddressServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            AddressRequest someAddressRequest = new Filler<AddressRequest>().Create();

            this.nominatimAddressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Address>> getAddressesTask =
                this.nominatimAddressProvider.GetAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getAddressesTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public void ShouldDescribeWhatNominatimSupports()
        {
            // given
            var nominatimConfiguration = new NominatimConfiguration
            {
                ServerUrl = "http://localhost:8080",
                UserAgent = "TerraMapTests/1.0"
            };

            var expectedAddressCapabilities = new AddressCapabilities
            {
                IsCoordinateSupported = true,
                IsBoundsSupported = true,
                IsCountryCodesSupported = true,
                MaximumResultCount = 40,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var nominatimAddressProvider = new NominatimAddressProvider(nominatimConfiguration);

            // then
            nominatimAddressProvider.Name.Should().Be("Nominatim");
            nominatimAddressProvider.Capabilities.Should().BeEquivalentTo(expectedAddressCapabilities);
        }

        [Theory]
        [InlineData(null, "TerraMapTests/1.0")]
        [InlineData("http://localhost:8080", null)]
        public void ShouldThrowArgumentExceptionOnCreateIfSettingIsMissing(string serverUrl, string userAgent)
        {
            // given
            var nominatimConfiguration = new NominatimConfiguration
            {
                ServerUrl = serverUrl,
                UserAgent = userAgent
            };

            // when
            Action createAction = () => new NominatimAddressProvider(nominatimConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
