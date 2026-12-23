// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using FluentAssertions;
using Microsoft.Maui;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using Moq;
using TerraMap.Maui.Tests.Unit.Dispatchers;
using TerraMap.Maui.Views.Bases;

namespace TerraMap.Maui.Tests.Unit.Views.Bases
{
    public class DragLayerBaseTests
    {
        public DragLayerBaseTests() =>
            DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());

        // On Android, a canvas asks for all the space that there is.
        [Fact]
        public void ShouldNotAskForSpace()
        {
            // given
            var viewHandlerMock = new Mock<IViewHandler>();

            viewHandlerMock.Setup(handler => handler.GetDesiredSize(It.IsAny<double>(), It.IsAny<double>()))
                .Returns((double width, double height) => new Size(width, height));

            var dragLayerBase = new DragLayerBase();
            dragLayerBase.Handler = viewHandlerMock.Object;

            // when
            Size size = ((IView)dragLayerBase).Measure(widthConstraint: 480, heightConstraint: 664);

            // then
            size.Should().Be(Size.Zero);
        }
    }
}
