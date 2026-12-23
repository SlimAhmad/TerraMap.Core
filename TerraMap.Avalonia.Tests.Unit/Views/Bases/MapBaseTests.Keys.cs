// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    public partial class MapBaseTests
    {
        [AvaloniaTheory]
        [InlineData(Key.Left, 100, 0)]
        [InlineData(Key.Right, -100, 0)]
        [InlineData(Key.Up, 0, 100)]
        [InlineData(Key.Down, 0, -100)]
        public void ShouldPanMapWhenArrowKeyIsPressed(Key arrowKey, double expectedX, double expectedY)
        {
            // given
            Window window = ShowMapWindow();
            ((MapBase)window.Content).Focus();

            // when
            window.KeyPress(arrowKey, RawInputModifiers.None, PhysicalKey.None, keySymbol: null);

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.PanAsync(expectedX, expectedY, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyPan(Times.Once());
        }
    }
}
