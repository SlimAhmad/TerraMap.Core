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

        [AvaloniaTheory]
        [InlineData(Key.OemPlus, 1)]
        [InlineData(Key.Add, 1)]
        [InlineData(Key.OemMinus, -1)]
        [InlineData(Key.Subtract, -1)]
        public void ShouldZoomMapAtItsCenterWhenPlusOrMinusIsPressed(Key zoomKey, double expectedZoomChange)
        {
            // given
            var center = new ScreenPoint(Width / 2, Height / 2);
            Window window = ShowMapWindow();
            ((MapBase)window.Content).Focus();

            // when
            window.KeyPress(zoomKey, RawInputModifiers.None, PhysicalKey.None, keySymbol: null);

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.ZoomAsync(center, expectedZoomChange, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [AvaloniaTheory]
        [InlineData(RawInputModifiers.Control)]
        [InlineData(RawInputModifiers.Alt)]
        [InlineData(RawInputModifiers.Meta)]
        public void ShouldLeaveShortcutsToApp(RawInputModifiers shortcutModifier)
        {
            // given
            Window window = ShowMapWindow();
            ((MapBase)window.Content).Focus();

            // when
            window.KeyPress(Key.Left, shortcutModifier, PhysicalKey.None, keySymbol: null);

            // then
            VerifyPan(Times.Never());
        }
    }
}
