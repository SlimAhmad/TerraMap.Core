// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using FluentAssertions;
using TerraMap.Avalonia.Views.Bases;
using TerraMap.Avalonia.Views.Components;

namespace TerraMap.Avalonia.Tests.Unit.Views.Components
{
    public sealed partial class MapComponentTests
    {
        [AvaloniaFact]
        public void ShouldPassItsNameToMap()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);
            AutomationProperties.SetName(mapComponent, "Deliveries in Lagos");

            // when
            ShowWindow(mapComponent);

            // then
            MapBase mapBase = mapComponent.GetVisualDescendants().OfType<MapBase>().Single();
            AutomationProperties.GetName(mapBase).Should().Be("Deliveries in Lagos");
        }

        [AvaloniaFact]
        public void ShouldTellScreenReadersWhatHappens()
        {
            // given . when
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);

            // then
            ProgressBar loading = mapComponent.FindControl<ProgressBar>("Loading");
            TextBlock error = mapComponent.FindControl<TextBlock>("Error");
            AutomationProperties.GetName(loading).Should().Be(mapComponent.LoadingText);
            AutomationProperties.GetLiveSetting(error).Should().Be(AutomationLiveSetting.Assertive);
        }
    }
}
