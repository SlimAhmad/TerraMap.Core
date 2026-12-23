// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Views.Components
{
    /// <summary>
    /// Shows a popup above a place on the map, or above a marker that it follows. Set
    /// <see cref="Title"/> and <see cref="Text"/> for a simple popup, or put your own control in it.
    /// Use it inside <see cref="MapComponent"/>.
    /// </summary>
    public partial class PopupComponent : OverlayBase
    {
        /// <summary>
        /// Defines the <see cref="Coordinate"/> property.
        /// </summary>
        public static readonly StyledProperty<Coordinate> CoordinateProperty =
            AvaloniaProperty.Register<PopupComponent, Coordinate>(nameof(Coordinate));

        /// <summary>
        /// Defines the <see cref="MarkerId"/> property.
        /// </summary>
        public static readonly StyledProperty<string> MarkerIdProperty =
            AvaloniaProperty.Register<PopupComponent, string>(nameof(MarkerId));

        /// <summary>
        /// Defines the <see cref="MarkerSourceId"/> property.
        /// </summary>
        public static readonly StyledProperty<string> MarkerSourceIdProperty =
            AvaloniaProperty.Register<PopupComponent, string>(nameof(MarkerSourceId), defaultValue: "markers");

        /// <summary>
        /// Defines the <see cref="Title"/> property.
        /// </summary>
        public static readonly StyledProperty<string> TitleProperty =
            AvaloniaProperty.Register<PopupComponent, string>(nameof(Title));

        /// <summary>
        /// Defines the <see cref="Text"/> property.
        /// </summary>
        public static readonly StyledProperty<string> TextProperty =
            AvaloniaProperty.Register<PopupComponent, string>(nameof(Text));

        /// <summary>
        /// Defines the <see cref="PopupContent"/> property.
        /// </summary>
        public static readonly StyledProperty<Control> PopupContentProperty =
            AvaloniaProperty.Register<PopupComponent, Control>(nameof(PopupContent));

        /// <summary>
        /// Defines the <see cref="IsOpen"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> IsOpenProperty =
            AvaloniaProperty.Register<PopupComponent, bool>(
                nameof(IsOpen),
                defaultValue: true,
                defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Defines the <see cref="HasCloseButton"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> HasCloseButtonProperty =
            AvaloniaProperty.Register<PopupComponent, bool>(nameof(HasCloseButton), defaultValue: true);

        /// <summary>
        /// Defines the <see cref="CloseText"/> property.
        /// </summary>
        public static readonly StyledProperty<string> CloseTextProperty =
            AvaloniaProperty.Register<PopupComponent, string>(nameof(CloseText), defaultValue: "Close");

        /// <summary>
        /// Defines the <see cref="HasFrame"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> HasFrameProperty =
            AvaloniaProperty.Register<PopupComponent, bool>(nameof(HasFrame), defaultValue: true);

        /// <summary>
        /// Defines the <see cref="Background"/> property.
        /// </summary>
        public static readonly StyledProperty<IBrush> BackgroundProperty =
            AvaloniaProperty.Register<PopupComponent, IBrush>(nameof(Background), Brushes.White);

        /// <summary>
        /// Defines the <see cref="Foreground"/> property.
        /// </summary>
        public static readonly StyledProperty<IBrush> ForegroundProperty =
            AvaloniaProperty.Register<PopupComponent, IBrush>(nameof(Foreground), Brush.Parse("#1F1F1F"));

        static PopupComponent() =>
            DistanceProperty.OverrideDefaultValue<PopupComponent>(8);

        public PopupComponent()
        {
            InitializeComponent();
            AutomationProperties.SetAccessibilityView(this, AccessibilityView.Content);
            AutomationProperties.SetControlTypeOverride(this, AutomationControlType.Group);
            ShowContent();
        }

        /// <summary>
        /// Gets or sets the place of the popup, or null to follow <see cref="MarkerId"/>.
        /// </summary>
        public Coordinate Coordinate
        {
            get => GetValue(CoordinateProperty);
            set => SetValue(CoordinateProperty, value);
        }

        /// <summary>
        /// Gets or sets the id of the marker that the popup follows, such as a vehicle that moves.
        /// </summary>
        public string MarkerId
        {
            get => GetValue(MarkerIdProperty);
            set => SetValue(MarkerIdProperty, value);
        }

        /// <summary>
        /// Gets or sets the id of the source that has the marker. The client of TerraMap.Markers
        /// uses "markers", unless its configuration has another layer id.
        /// </summary>
        public string MarkerSourceId
        {
            get => GetValue(MarkerSourceIdProperty);
            set => SetValue(MarkerSourceIdProperty, value);
        }

        /// <summary>
        /// Gets or sets the title. Screen readers also read it as the name of the popup, so set it
        /// for your own content too.
        /// </summary>
        public string Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        /// <summary>
        /// Gets or sets the text below the title.
        /// </summary>
        public string Text
        {
            get => GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        /// <summary>
        /// Gets or sets your own control, which replaces the title and the text.
        /// </summary>
        [Content]
        public Control PopupContent
        {
            get => GetValue(PopupContentProperty);
            set => SetValue(PopupContentProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the popup is there. It becomes false when the user closes the popup.
        /// </summary>
        public bool IsOpen
        {
            get => GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the popup has a button that closes it.
        /// </summary>
        public bool HasCloseButton
        {
            get => GetValue(HasCloseButtonProperty);
            set => SetValue(HasCloseButtonProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that screen readers read for the button that closes the popup.
        /// </summary>
        public string CloseText
        {
            get => GetValue(CloseTextProperty);
            set => SetValue(CloseTextProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the popup has a box with an arrow around the content. Without it, the
        /// content has no style of its own.
        /// </summary>
        public bool HasFrame
        {
            get => GetValue(HasFrameProperty);
            set => SetValue(HasFrameProperty, value);
        }

        /// <summary>
        /// Gets or sets the color of the box and its arrow.
        /// </summary>
        public IBrush Background
        {
            get => GetValue(BackgroundProperty);
            set => SetValue(BackgroundProperty, value);
        }

        /// <summary>
        /// Gets or sets the color of the text in the box.
        /// </summary>
        public IBrush Foreground
        {
            get => GetValue(ForegroundProperty);
            set => SetValue(ForegroundProperty, value);
        }

        /// <inheritdoc />
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property.OwnerType == typeof(PopupComponent))
            {
                ShowContent();
            }
        }

        private void ShowContent()
        {
            Anchor = CreateAnchor();
            AutomationProperties.SetName(this, Title);
            TitleText.Text = Title;
            TitleText.IsVisible = Title is not null;
            BodyText.Text = Text;
            BodyText.IsVisible = Text is not null;
            SimpleContent.IsVisible = PopupContent is null;
            CustomContent.Child = PopupContent;
            CloseButton.IsVisible = HasCloseButton;
            AutomationProperties.SetName(CloseButton, CloseText);
            ShowFrame();
        }

        private void ShowFrame()
        {
            Frame.Classes.Set("map-popup-frame", HasFrame);
            Frame.Background = HasFrame ? Background : null;
            Arrow.Fill = Background;
            Arrow.IsVisible = HasFrame;

            if (HasFrame)
            {
                TextElement.SetForeground(Frame, Foreground);
                TextElement.SetForeground(CloseButton, Foreground);
            }
            else
            {
                Frame.ClearValue(TextElement.ForegroundProperty);
                CloseButton.ClearValue(TextElement.ForegroundProperty);
            }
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

        private void OnCloseButtonClick(object sender, RoutedEventArgs eventArgs) =>
            SetCurrentValue(IsOpenProperty, false);
    }
}
