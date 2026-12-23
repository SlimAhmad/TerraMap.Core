// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Vroom.Brokers.Vrooms
{
    internal class RouteProfileConverter : JsonConverter<RouteProfile>
    {
        private readonly Dictionary<RouteProfile, string> profileNames;

        public RouteProfileConverter(Dictionary<RouteProfile, string> profileNames) =>
            this.profileNames = profileNames;

        public override RouteProfile Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options) =>
                throw new NotSupportedException("The server never sends a way to travel.");

        public override void Write(
            Utf8JsonWriter writer,
            RouteProfile value,
            JsonSerializerOptions options) =>
                writer.WriteStringValue(this.profileNames[value]);
    }
}
