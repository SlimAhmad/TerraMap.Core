// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Core.Clients.Capabilities;
using TerraMap.Core.Models.Clients.Capabilities.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Views.Brokers.Loggings;
using TerraMap.Views.Services.Views.MapViews;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Views.Tests.Unit.Services.Views.MapViews
{
    public partial class MapViewServiceTests
    {
        private readonly Mock<ICapabilityClient> capabilityClientMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapViewService mapViewService;

        public MapViewServiceTests()
        {
            this.capabilityClientMock = new Mock<ICapabilityClient>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapViewService = new MapViewService(
                capabilityClient: this.capabilityClientMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new CapabilityClientDependencyException(
                    message: GetRandomString(),
                    innerException: innerException,
                    data: innerException.Data),

                new CapabilityClientServiceException(
                    message: GetRandomString(),
                    innerException: innerException,
                    data: innerException.Data)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static MapCapabilities CreateRandomMapCapabilities() =>
            new Filler<MapCapabilities>().Create();
    }
}
