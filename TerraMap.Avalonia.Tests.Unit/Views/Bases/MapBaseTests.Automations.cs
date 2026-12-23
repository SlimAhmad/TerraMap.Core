// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Headless.XUnit;
using FluentAssertions;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    public partial class MapBaseTests
    {
        [AvaloniaFact]
        public void ShouldTellScreenReadersThatItIsMap()
        {
            // given
            var mapBase = new MapBase();

            // when
            AutomationPeer automationPeer = ControlAutomationPeer.CreatePeerForElement(mapBase);

            // then
            automationPeer.GetName().Should().Be("Map");
            automationPeer.GetLocalizedControlType().Should().Be("map");
            automationPeer.IsControlElement().Should().BeTrue();
            automationPeer.IsKeyboardFocusable().Should().BeTrue();
        }

        [AvaloniaFact]
        public void ShouldTellScreenReadersNameOfApp()
        {
            // given
            var mapBase = new MapBase();
            AutomationProperties.SetName(mapBase, "Deliveries in Lagos");

            // when
            AutomationPeer automationPeer = ControlAutomationPeer.CreatePeerForElement(mapBase);

            // then
            automationPeer.GetName().Should().Be("Deliveries in Lagos");
        }
    }
}
