// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Tynamix.ObjectFiller;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    internal static class FillerExtensions
    {
        public static Filler<T> WithDates<T>(this Filler<T> filler) where T : class
        {
            filler.Setup()
                .OnType<DateTimeOffset>().Use(DateTimeOffset.UtcNow)
                .OnType<DateTimeOffset?>().Use(DateTimeOffset.UtcNow);

            return filler;
        }
    }
}
