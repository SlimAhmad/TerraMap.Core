// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Core.Brokers.Addresses;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Services.Foundations.Addresses;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Addresses
{
    public partial class AddressServiceTests
    {
        private readonly Mock<IAddressBroker> addressBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IAddressService addressService;

        public AddressServiceTests()
        {
            this.addressBrokerMock = new Mock<IAddressBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.addressService = new AddressService(
                addressBroker: this.addressBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakeAddressProviderDependencyException(GetRandomString()),
                new FakeAddressProviderServiceException(GetRandomString())
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static AddressRequest CreateRandomAddressRequest() =>
            new AddressRequest { Query = GetRandomString(), Language = GetRandomString() };

        private static AddressCapabilities CreateAddressCapabilities()
        {
            var addressCapabilities = new AddressCapabilities();
            addressCapabilities.MaximumResultCount = 40;

            return addressCapabilities;
        }

        private static List<Address> CreateRandomAddresses() =>
            new Filler<Address>().Create(count: GetRandomNumber()).ToList();

        private void SetupCapabilities(AddressCapabilities addressCapabilities)
        {
            this.addressBrokerMock.Setup(broker =>
                broker.GetAddressCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(addressCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.addressBrokerMock.Verify(broker =>
                broker.GetAddressCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.addressBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
