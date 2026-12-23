// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using Avalonia.Automation.Peers;

namespace TerraMap.Avalonia.Views.Bases
{
    internal class MapAutomationPeer : ControlAutomationPeer
    {
        private const string DefaultName = "Map";

        public MapAutomationPeer(MapBase mapBase)
            : base(mapBase)
        { }

        protected override AutomationControlType GetAutomationControlTypeCore() =>
            AutomationControlType.Custom;

        protected override string GetLocalizedControlTypeCore() =>
            "map";

        protected override string GetNameCore()
        {
            string name = base.GetNameCore();

            return string.IsNullOrWhiteSpace(name) ? DefaultName : name;
        }

        protected override bool IsControlElementCore() =>
            true;

        protected override bool IsContentElementCore() =>
            true;
    }
}
