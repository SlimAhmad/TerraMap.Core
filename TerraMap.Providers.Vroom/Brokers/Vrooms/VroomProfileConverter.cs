// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;

namespace TerraMap.Providers.Vroom.Brokers.Vrooms
{
    // A vehicle with a matrix of its own needs no routing server, so the matrix takes the place of its name.
    internal class VroomProfileConverter : JsonConverter<VroomProfile>
    {
        private readonly Dictionary<RouteProfile, string> profileNames;

        public VroomProfileConverter(Dictionary<RouteProfile, string> profileNames) =>
            this.profileNames = profileNames;

        public override VroomProfile Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options) =>
                throw new NotSupportedException("The server never sends a way to travel.");

        public override void Write(
            Utf8JsonWriter writer,
            VroomProfile value,
            JsonSerializerOptions options) =>
                writer.WriteStringValue(value.MatrixName ?? this.profileNames[value.RouteProfile]);
    }
}
