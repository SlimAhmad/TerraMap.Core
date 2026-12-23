// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Maui.Views.Bases;

namespace TerraMap.Maui.Views.Components
{
    /// <summary>
    /// Shows a popup above a place on the map, or above a marker that it follows. Set
    /// <see cref="Title"/> and <see cref="Text"/> for a simple popup, or put your own view in it.
    /// Use it inside <see cref="MapComponent"/>.
    /// </summary>
    [ContentProperty(nameof(PopupContent))]
    public partial class PopupComponent : OverlayBase
    {
        /// <summary>
        /// Defines the <see cref="Coordinate"/> property.
        /// </summary>
        public static readonly BindableProperty CoordinateProperty =
            CreateProperty(nameof(Coordinate), typeof(Coordinate));

        /// <summary>
        /// Defines the <see cref="MarkerId"/> property.
        /// </summary>
        public static readonly BindableProperty MarkerIdProperty =
            CreateProperty(nameof(MarkerId), typeof(string));

        /// <summary>
        /// Defines the <see cref="MarkerSourceId"/> property.
        /// </summary>
        public static readonly BindableProperty MarkerSourceIdProperty =
            CreateProperty(nameof(MarkerSourceId), typeof(string), defaultValue: "markers");

        /// <summary>
        /// Defines the <see cref="Title"/> property.
        /// </summary>
        public static readonly BindableProperty TitleProperty =
            CreateProperty(nameof(Title), typeof(string));

        /// <summary>
        /// Defines the <see cref="Text"/> property.
        /// </summary>
        public static readonly BindableProperty TextProperty =
            CreateProperty(nameof(Text), typeof(string));

        /// <summary>
        /// Defines the <see cref="PopupContent"/> property.
        /// </summary>
        public static readonly BindableProperty PopupContentProperty =
            CreateProperty(nameof(PopupContent), typeof(View));

        /// <summary>
        /// Defines the <see cref="IsOpen"/> property.
        /// </summary>
        public static readonly BindableProperty IsOpenProperty =
            CreateProperty(nameof(IsOpen), typeof(bool), defaultValue: true, BindingMode.TwoWay);

        /// <summary>
        /// Defines the <see cref="HasCloseButton"/> property.
        /// </summary>
        public static readonly BindableProperty HasCloseButtonProperty =
            CreateProperty(nameof(HasCloseButton), typeof(bool), defaultValue: true);

        /// <summary>
        /// Defines the <see cref="CloseText"/> property.
        /// </summary>
        public static readonly BindableProperty CloseTextProperty =
            CreateProperty(nameof(CloseText), typeof(string), defaultValue: "Close");

        /// <summary>
        /// Defines the <see cref="HasFrame"/> property.
        /// </summary>
        public static readonly BindableProperty HasFrameProperty =
            CreateProperty(nameof(HasFrame), typeof(bool), defaultValue: true);

        /// <summary>
        /// Defines the <see cref="FrameColor"/> property.
        /// </summary>
        public static readonly BindableProperty FrameColorProperty =
            CreateProperty(nameof(FrameColor), typeof(Color), defaultValue: Colors.White);

        /// <summary>
        /// Defines the <see cref="TextColor"/> property.
        /// </summary>
        public static readonly BindableProperty TextColorProperty =
            CreateProperty(nameof(TextColor), typeof(Color), defaultValue: Color.FromArgb("#1F1F1F"));

        public PopupComponent()
        {
            InitializeComponent();
            Distance = 8;
            ShowContent();
        }

        /// <summary>
        /// Gets or sets the place of the popup, or null to follow <see cref="MarkerId"/>.
        /// </summary>
        public Coordinate Coordinate
        {
            get => (Coordinate)GetValue(CoordinateProperty);
            set => SetValue(CoordinateProperty, value);
        }

        /// <summary>
        /// Gets or sets the id of the marker that the popup follows, such as a vehicle that moves.
        /// </summary>
        public string MarkerId
        {
            get => (string)GetValue(MarkerIdProperty);
            set => SetValue(MarkerIdProperty, value);
        }

        /// <summary>
        /// Gets or sets the id of the source that has the marker. The client of TerraMap.Markers
        /// uses "markers", unless its configuration has another layer id.
        /// </summary>
        public string MarkerSourceId
        {
            get => (string)GetValue(MarkerSourceIdProperty);
            set => SetValue(MarkerSourceIdProperty, value);
        }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        /// <summary>
        /// Gets or sets the text below the title.
        /// </summary>
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        /// <summary>
        /// Gets or sets your own view, which replaces the title and the text.
        /// </summary>
        public View PopupContent
        {
            get => (View)GetValue(PopupContentProperty);
            set => SetValue(PopupContentProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the popup is there. It becomes false when the user closes the popup.
        /// </summary>
        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the popup has a button that closes it.
        /// </summary>
        public bool HasCloseButton
        {
            get => (bool)GetValue(HasCloseButtonProperty);
            set => SetValue(HasCloseButtonProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that screen readers read for the button that closes the popup.
        /// </summary>
        public string CloseText
        {
            get => (string)GetValue(CloseTextProperty);
            set => SetValue(CloseTextProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the popup has a box with an arrow around the content.
        /// </summary>
        public bool HasFrame
        {
            get => (bool)GetValue(HasFrameProperty);
            set => SetValue(HasFrameProperty, value);
        }

        /// <summary>
        /// Gets or sets the color of the box and its arrow.
        /// </summary>
        public Color FrameColor
        {
            get => (Color)GetValue(FrameColorProperty);
            set => SetValue(FrameColorProperty, value);
        }

        /// <summary>
        /// Gets or sets the color of the title, the text and the button that closes the popup. Your
        /// own view has its own colors.
        /// </summary>
        public Color TextColor
        {
            get => (Color)GetValue(TextColorProperty);
            set => SetValue(TextColorProperty, value);
        }

        private static BindableProperty CreateProperty(
            string propertyName,
            Type propertyType,
            object defaultValue = null,
            BindingMode bindingMode = BindingMode.OneWay)
        {
            return BindableProperty.Create(
                propertyName,
                propertyType,
                typeof(PopupComponent),
                defaultValue,
                bindingMode,
                propertyChanged: (bindable, _, _) => ((PopupComponent)bindable).ShowContent());
        }

        private void ShowContent()
        {
            Anchor = CreateAnchor();
            TitleLabel.Text = Title;
            TitleLabel.TextColor = TextColor;
            TitleLabel.IsVisible = Title is not null;
            BodyLabel.Text = Text;
            BodyLabel.TextColor = TextColor;
            BodyLabel.IsVisible = Text is not null;
            SimpleContent.IsVisible = PopupContent is null;
            CustomContent.Content = PopupContent;
            CloseButton.IsVisible = HasCloseButton;
            CloseButton.TextColor = TextColor;
            SemanticProperties.SetDescription(CloseButton, CloseText);
            ShowFrame();
        }

        private void ShowFrame()
        {
            PopupFrame.Style = (Style)Resources[HasFrame ? "MapPopupFrame" : "MapPopupWithoutFrame"];
            PopupFrame.BackgroundColor = HasFrame ? FrameColor : Colors.Transparent;
            Arrow.Fill = new SolidColorBrush(FrameColor);
            Arrow.IsVisible = HasFrame;
        }

        private MapAnchor CreateAnchor()
        {
            return IsOpen is false || (Coordinate is null && MarkerId is null)
                ? null
                : new MapAnchor
                {
                    Coordinate = Coordinate,
                    SourceId = MarkerSourceId,
                    FeatureId = MarkerId
                };
        }

        private void OnCloseButtonClicked(object sender, EventArgs eventArgs) =>
            IsOpen = false;
    }
}
