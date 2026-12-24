// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    public sealed partial class NativeMapBaseTests
    {
        [AvaloniaFact]
        public void ShouldMoveNativeViewWhenPageAroundItSlides()
        {
            // given
            NativeMapBase nativeMapBase = CreateNativeMapBase();
            var page = new Border();
            page.Child = nativeMapBase;
            ShowWindow(page);
            List<Rect> actualBounds = RecordNativeBounds(nativeMapBase);
            var translateTransform = new TranslateTransform();

            // when
            translateTransform.X = 400;
            page.RenderTransform = translateTransform;
            Dispatcher.UIThread.RunJobs();
            translateTransform.X = 120;
            Dispatcher.UIThread.RunJobs();
            page.RenderTransform = null;
            Dispatcher.UIThread.RunJobs();

            // then
            actualBounds.Should().Equal(
                new Rect(x: 400, y: 0, width: 400, height: 300),
                new Rect(x: 120, y: 0, width: 400, height: 300),
                new Rect(x: 0, y: 0, width: 400, height: 300));
        }

        [AvaloniaFact]
        public void ShouldNotMoveNativeViewOnceItLeftThePage()
        {
            // given
            NativeMapBase nativeMapBase = CreateNativeMapBase();
            var translateTransform = new TranslateTransform();
            var page = new Border();
            page.RenderTransform = translateTransform;
            page.Child = nativeMapBase;
            ShowWindow(page);
            page.Child = null;
            Dispatcher.UIThread.RunJobs();
            List<Rect> actualBounds = RecordNativeBounds(nativeMapBase);

            // when
            translateTransform.X = 120;
            page.RenderTransform = null;
            Dispatcher.UIThread.RunJobs();

            // then
            actualBounds.Should().BeEmpty();
        }

        // The headless platform of Avalonia has no native views, so the test takes their place.
        private static List<Rect> RecordNativeBounds(NativeMapBase nativeMapBase)
        {
            var nativeBounds = new List<Rect>();
            var attachmentMock = new Mock<INativeControlHostControlTopLevelAttachment>();

            attachmentMock.Setup(attachment =>
                attachment.ShowInBounds(It.IsAny<Rect>()))
                    .Callback<Rect>(nativeBounds.Add);

            SetHostField(nativeMapBase, fieldName: "_currentHost", new Mock<INativeControlHostImpl>().Object);
            SetHostField(nativeMapBase, fieldName: "_attachment", attachmentMock.Object);

            return nativeBounds;
        }

        private static void SetHostField(NativeMapBase nativeMapBase, string fieldName, object value)
        {
            typeof(NativeControlHost)
                .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(nativeMapBase, value);
        }
    }
}
