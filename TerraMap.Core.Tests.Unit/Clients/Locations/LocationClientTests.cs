// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.Locations;
using TerraMap.Core.Models.Services.Processings.Locations.Exceptions;
using TerraMap.Core.Services.Processings.Locations;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Locations
{
    public partial class LocationClientTests
    {
        private readonly Mock<ILocationProcessingService> locationProcessingServiceMock;
        private readonly ILocationClient locationClient;

        public LocationClientTests()
        {
            this.locationProcessingServiceMock = new Mock<ILocationProcessingService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.locationProcessingServiceMock.Object)
                    .BuildServiceProvider();

            this.locationClient = new LocationClient(serviceProvider);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationProcessingDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationProcessingDependencyException(GetRandomString(), innerException),
                new LocationProcessingServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
