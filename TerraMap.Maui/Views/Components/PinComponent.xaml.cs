// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Maui.Views.Bases;
using TerraMap.Views.Models.Components;

namespace TerraMap.Maui.Views.Components
{
    /// <summary>
    /// Shows a pin that the user can move to choose a place, such as a pickup point. The user drags
    /// it or taps the map. Use it inside <see cref="MapComponent"/>.
    /// </summary>
    [ContentProperty(nameof(PinContent))]
    public partial class PinComponent : OverlayBase
    {
        /// <summary>
        /// Defines the <see cref="Coordinate"/> property.
        /// </summary>
        public static readonly BindableProperty CoordinateProperty =
            BindableProperty.Create(nameof(Coordinate), typeof(Coordinate), typeof(PinComponent),
                defaultBindingMode: BindingMode.TwoWay,
                propertyChanged: (bindable, _, _) => ((PinComponent)bindable).ShowCoordinate());

        /// <summary>
        /// Defines the <see cref="IsDraggable"/> property.
        /// </summary>
        public static readonly BindableProperty IsDraggableProperty =
            BindableProperty.Create(nameof(IsDraggable), typeof(bool), typeof(PinComponent), defaultValue: true,
                propertyChanged: (bindable, _, _) => ((PinComponent)bindable).ShowPin());

        /// <summary>
        /// Defines the <see cref="IsMovedByTap"/> property.
        /// </summary>
        public static readonly BindableProperty IsMovedByTapProperty =
            BindableProperty.Create(nameof(IsMovedByTap), typeof(bool), typeof(PinComponent), defaultValue: false);

        /// <summary>
        /// Defines the <see cref="Label"/> property.
        /// </summary>
        public static readonly BindableProperty LabelProperty =
            BindableProperty.Create(nameof(Label), typeof(string), typeof(PinComponent), defaultValue: "Pin",
                propertyChanged: (bindable, _, _) => ((PinComponent)bindable).ShowPin());

        /// <summary>
        /// Defines the <see cref="PinContent"/> property.
        /// </summary>
        public static readonly BindableProperty PinContentProperty =
            BindableProperty.Create(nameof(PinContent), typeof(View), typeof(PinComponent),
                propertyChanged: (bindable, _, _) => ((PinComponent)bindable).ShowPin());

        /// <summary>
        /// Defines the <see cref="PinColor"/> property.
        /// </summary>
        public static readonly BindableProperty PinColorProperty =
            BindableProperty.Create(nameof(PinColor), typeof(Color), typeof(PinComponent),
                defaultValue: Color.FromArgb("#D32F2F"),
                propertyChanged: (bindable, _, _) => ((PinComponent)bindable).ShowPin());

        public PinComponent()
        {
            InitializeComponent();
            UseDragLayer(DragLayer);
            ShowPin();
        }

        /// <summary>
        /// Occurs only when the user has chosen a place, so it's the time to look up its address.
        /// </summary>
        public event EventHandler<PlaceChosenEventArgs> Chosen;

        /// <summary>
        /// Gets or sets where the pin is. It changes while the user moves the pin. Without a
        /// coordinate, the pin appears when the user taps the map, if <see cref="IsMovedByTap"/> is set.
        /// </summary>
        public Coordinate Coordinate
        {
            get => (Coordinate)GetValue(CoordinateProperty);
            set => SetValue(CoordinateProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the user can drag the pin.
        /// </summary>
        public bool IsDraggable
        {
            get => (bool)GetValue(IsDraggableProperty);
            set => SetValue(IsDraggableProperty, value);
        }

        /// <summary>
        /// Gets or sets whether a tap on the map moves the pin there. Set it for people who can't drag.
        /// </summary>
        public bool IsMovedByTap
        {
            get => (bool)GetValue(IsMovedByTapProperty);
            set => SetValue(IsMovedByTapProperty, value);
        }

        /// <summary>
        /// Gets or sets the name that screen readers read for the pin.
        /// </summary>
        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }

        /// <summary>
        /// Gets or sets your own pin, or null for the default one. The middle of its bottom edge is
        /// at the coordinate.
        /// </summary>
        public View PinContent
        {
            get => (View)GetValue(PinContentProperty);
            set => SetValue(PinContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the color of the default pin.
        /// </summary>
        public Color PinColor
        {
            get => (Color)GetValue(PinColorProperty);
            set => SetValue(PinColorProperty, value);
        }

        /// <inheritdoc />
        protected override void OnMoved(OverlayMovedEventArgs eventArgs)
        {
            base.OnMoved(eventArgs);
            MoveTo(eventArgs.Coordinate, eventArgs.IsFinished);
        }

        /// <inheritdoc />
        protected override void OnRendererChanged(IOverlayMapRenderer oldRenderer, IOverlayMapRenderer newRenderer)
        {
            base.OnRendererChanged(oldRenderer, newRenderer);

            if (oldRenderer is not null)
            {
                oldRenderer.MapTapped -= OnMapTapped;
            }

            if (newRenderer is not null)
            {
                newRenderer.MapTapped += OnMapTapped;
            }
        }

        private void ShowPin()
        {
            Shape.Fill = new SolidColorBrush(PinColor);
            DefaultPin.IsVisible = PinContent is null;
            CustomPin.Content = PinContent;
            DragLayer.InputTransparent = IsDraggable is false;
            SemanticProperties.SetDescription(DragLayer, Label);
        }

        private void ShowCoordinate()
        {
            var mapAnchor = new MapAnchor();
            mapAnchor.Coordinate = Coordinate;
            Anchor = Coordinate is null ? null : mapAnchor;
        }

        private void OnMapTapped(object sender, MapTappedEventArgs eventArgs) =>
            Dispatcher.Dispatch(() => MoveToTap(eventArgs.Coordinate));

        private void MoveToTap(Coordinate coordinate)
        {
            if (IsMovedByTap)
            {
                MoveTo(coordinate, isChosen: true);
            }
        }

        private void MoveTo(Coordinate coordinate, bool isChosen)
        {
            Coordinate = coordinate;

            if (isChosen)
            {
                Chosen?.Invoke(this, new PlaceChosenEventArgs(coordinate));
            }
        }
    }
}
