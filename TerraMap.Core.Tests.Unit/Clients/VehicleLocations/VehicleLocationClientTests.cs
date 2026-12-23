// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Clients.VehicleLocations;
using TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions;
using TerraMap.Core.Services.Foundations.VehicleLocations;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.VehicleLocations
{
    public partial class VehicleLocationClientTests
    {
        private readonly Mock<IVehicleLocationService> vehicleLocationServiceMock;
        private readonly IVehicleLocationClient vehicleLocationClient;

        public VehicleLocationClientTests()
        {
            this.vehicleLocationServiceMock = new Mock<IVehicleLocationService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.vehicleLocationServiceMock.Object)
                    .BuildServiceProvider();

            this.vehicleLocationClient = new VehicleLocationClient(serviceProvider);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new VehicleLocationValidationException(GetRandomString(), innerException),
                new VehicleLocationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new VehicleLocationDependencyException(GetRandomString(), innerException),
                new VehicleLocationServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static VehicleLocationRequest CreateRandomVehicleLocationRequest() =>
            new VehicleLocationRequest { ChangedAfterVersion = new IntRange(min: 2, max: 10).GetValue() };
    }
}
