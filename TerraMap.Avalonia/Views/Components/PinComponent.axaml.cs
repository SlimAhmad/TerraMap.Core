// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.Threading;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Avalonia.Views.Bases;
using TerraMap.Views.Models.Components;

namespace TerraMap.Avalonia.Views.Components
{
    /// <summary>
    /// Shows a pin that the user can move to choose a place, such as a pickup point. The user drags
    /// it, moves it with the arrow keys, or taps the map. Use it inside <see cref="MapComponent"/>.
    /// </summary>
    public partial class PinComponent : OverlayBase
    {
        /// <summary>
        /// Defines the <see cref="Coordinate"/> property.
        /// </summary>
        public static readonly StyledProperty<Coordinate> CoordinateProperty =
            AvaloniaProperty.Register<PinComponent, Coordinate>(
                nameof(Coordinate),
                defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Defines the <see cref="IsMovedByTap"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> IsMovedByTapProperty =
            AvaloniaProperty.Register<PinComponent, bool>(nameof(IsMovedByTap));

        /// <summary>
        /// Defines the <see cref="Label"/> property.
        /// </summary>
        public static readonly StyledProperty<string> LabelProperty =
            AvaloniaProperty.Register<PinComponent, string>(nameof(Label), defaultValue: "Pin");

        /// <summary>
        /// Defines the <see cref="MovableText"/> property.
        /// </summary>
        public static readonly StyledProperty<string> MovableTextProperty =
            AvaloniaProperty.Register<PinComponent, string>(
                nameof(MovableText),
                defaultValue: "Move the pin with the arrow keys");

        /// <summary>
        /// Defines the <see cref="PinContent"/> property.
        /// </summary>
        public static readonly StyledProperty<Control> PinContentProperty =
            AvaloniaProperty.Register<PinComponent, Control>(nameof(PinContent));

        /// <summary>
        /// Defines the <see cref="Fill"/> property.
        /// </summary>
        public static readonly StyledProperty<IBrush> FillProperty =
            AvaloniaProperty.Register<PinComponent, IBrush>(nameof(Fill), Brush.Parse("#D32F2F"));

        static PinComponent() =>
            IsDraggableProperty.OverrideDefaultValue<PinComponent>(true);

        public PinComponent()
        {
            InitializeComponent();
            AutomationProperties.SetAccessibilityView(Pin, AccessibilityView.Content);
            AutomationProperties.SetControlTypeOverride(Pin, AutomationControlType.Custom);
        }

        /// <summary>
        /// Occurs only when the user has chosen a place, so it's the time to look up its address.
        /// </summary>
        public event EventHandler<PlaceChosenEventArgs> Chosen { add { } remove { } }

        /// <summary>
        /// Gets or sets where the pin is. It changes while the user moves the pin. Without a
        /// coordinate, the pin appears when the user taps the map, if <see cref="IsMovedByTap"/> is set.
        /// </summary>
        public Coordinate Coordinate
        {
            get => GetValue(CoordinateProperty);
            set => SetValue(CoordinateProperty, value);
        }

        /// <summary>
        /// Gets or sets whether a tap on the map moves the pin there.
        /// </summary>
        public bool IsMovedByTap
        {
            get => GetValue(IsMovedByTapProperty);
            set => SetValue(IsMovedByTapProperty, value);
        }

        /// <summary>
        /// Gets or sets the name that screen readers read for the pin.
        /// </summary>
        public string Label
        {
            get => GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }

        /// <summary>
        /// Gets or sets how screen readers explain a pin that the user can move.
        /// </summary>
        public string MovableText
        {
            get => GetValue(MovableTextProperty);
            set => SetValue(MovableTextProperty, value);
        }

        /// <summary>
        /// Gets or sets your own pin, or null for the default one. The middle of its bottom edge is
        /// at the coordinate.
        /// </summary>
        [Content]
        public Control PinContent
        {
            get => GetValue(PinContentProperty);
            set => SetValue(PinContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the color of the default pin.
        /// </summary>
        public IBrush Fill
        {
            get => GetValue(FillProperty);
            set => SetValue(FillProperty, value);
        }
    }
}
