// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Text.Json.Nodes;
using FluentAssertions;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Styles.Tests.Unit
{
    public class MapboxStyleOptionsTests
    {
        [Theory]
        [InlineData(MapLightType.Day, "day")]
        [InlineData(MapLightType.Dawn, "dawn")]
        [InlineData(MapLightType.Dusk, "dusk")]
        [InlineData(MapLightType.Night, "night")]
        public void ShouldCreateLight(MapLightType mapLightType, string expectedLight)
        {
            // given
            var mapStyleOptions = new MapStyleOptions();
            mapStyleOptions.Light = mapLightType;

            // when
            JsonObject actualOptions = MapboxStyleOptions.Create(mapStyleOptions);

            // then
            actualOptions["lightPreset"].GetValue<string>().Should().Be(expectedLight);
        }

        [Fact]
        public void ShouldCreateLookOfMapboxByDefault()
        {
            // given
            string expectedOptions =
                """{"lightPreset":"day","show3dObjects":true,"show3dFacades":false,"showHdRoads":false}""";

            // when
            JsonObject actualOptions = MapboxStyleOptions.Create(new MapStyleOptions());

            // then
            actualOptions.ToJsonString().Should().Be(expectedOptions);
        }

        [Fact]
        public void ShouldCreateDetails()
        {
            // given
            var mapStyleOptions = new MapStyleOptions
            {
                AreObjectsShown = false,
                AreFacadesShown = true,
                AreLanesShown = true
            };

            string expectedOptions =
                """{"lightPreset":"day","show3dObjects":false,"show3dFacades":true,"showHdRoads":true}""";

            // when
            JsonObject actualOptions = MapboxStyleOptions.Create(mapStyleOptions);

            // then
            actualOptions.ToJsonString().Should().Be(expectedOptions);
        }

        [Fact]
        public void ShouldMarkOnlyStandardStylesAsAdjustable()
        {
            // when
            var adjustableMapStyles = MapboxStyles.CreateAll().FindAll(style => style.IsAdjustable);

            // then
            adjustableMapStyles.ConvertAll(style => style.Id).Should().Equal("standard", "standard-satellite");
        }
    }
}
