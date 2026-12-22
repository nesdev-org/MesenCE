using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using System;

namespace Mesen.Controls
{
	public class MesenSlider : UserControl
	{
		public static readonly StyledProperty<int> MinimumProperty = AvaloniaProperty.Register<MesenSlider, int>(nameof(Minimum));
		public static readonly StyledProperty<int> MaximumProperty = AvaloniaProperty.Register<MesenSlider, int>(nameof(Maximum));
		public static readonly StyledProperty<int> ValueProperty = AvaloniaProperty.Register<MesenSlider, int>(nameof(Value), 0, false, Avalonia.Data.BindingMode.TwoWay);
		public static readonly StyledProperty<string> TextProperty = AvaloniaProperty.Register<MesenSlider, string>(nameof(Text), "");
		public static readonly StyledProperty<bool> HideValueProperty = AvaloniaProperty.Register<MesenSlider, bool>(nameof(HideValue));
		public static readonly StyledProperty<bool> PlainValueProperty = AvaloniaProperty.Register<MesenSlider, bool>(nameof(PlainValue));
		public static readonly StyledProperty<int> TickFrequencyProperty = AvaloniaProperty.Register<MesenSlider, int>(nameof(TickFrequency), 10);
		public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<MesenSlider, Orientation>(nameof(Orientation));

		public static readonly StyledProperty<int?> SoftLimitProperty = AvaloniaProperty.Register<MesenSlider, int?>(nameof(SoftLimit));
		public static readonly StyledProperty<string?> SoftLimitWarningProperty = AvaloniaProperty.Register<MesenSlider, string?>(nameof(SoftLimitWarning));

		private const double SoftLimitSnapRatio = 0.03;

		private Slider _slider = null!;
		private bool _isDragging = false;

		public int Minimum
		{
			get { return GetValue(MinimumProperty); }
			set { SetValue(MinimumProperty, value); }
		}

		public int Maximum
		{
			get { return GetValue(MaximumProperty); }
			set { SetValue(MaximumProperty, value); }
		}

		public int Value
		{
			get { return GetValue(ValueProperty); }
			set { SetValue(ValueProperty, value); }
		}

		public string Text
		{
			get { return GetValue(TextProperty); }
			set { SetValue(TextProperty, value); }
		}

		public bool HideValue
		{
			get { return GetValue(HideValueProperty); }
			set { SetValue(HideValueProperty, value); }
		}

		public bool PlainValue
		{
			get { return GetValue(PlainValueProperty); }
			set { SetValue(PlainValueProperty, value); }
		}

		public int TickFrequency
		{
			get { return GetValue(TickFrequencyProperty); }
			set { SetValue(TickFrequencyProperty, value); }
		}

		public Orientation Orientation
		{
			get { return GetValue(OrientationProperty); }
			set { SetValue(OrientationProperty, value); }
		}

		public int? SoftLimit
		{
			get { return GetValue(SoftLimitProperty); }
			set { SetValue(SoftLimitProperty, value); }
		}

		public string? SoftLimitWarning
		{
			get { return GetValue(SoftLimitWarningProperty); }
			set { SetValue(SoftLimitWarningProperty, value); }
		}

		static MesenSlider()
		{
			ValueProperty.Changed.AddClassHandler<MesenSlider>((s, e) => s.UpdateSoftLimitState());
			SoftLimitProperty.Changed.AddClassHandler<MesenSlider>((s, e) => s.UpdateSoftLimitState());
		}

		public MesenSlider()
		{
			InitializeComponent();

			_slider = this.GetControl<Slider>("Slider");

			_slider.AddHandler(PointerPressedEvent, (s, e) => _isDragging = e.GetCurrentPoint(_slider).Properties.IsLeftButtonPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
			_slider.AddHandler(PointerReleasedEvent, (s, e) => _isDragging = false, handledEventsToo: true);
			_slider.AddHandler(PointerCaptureLostEvent, (s, e) => _isDragging = false, handledEventsToo: true);
		}

		private void InitializeComponent()
		{
			AvaloniaXamlLoader.Load(this);
		}

		private void UpdateSoftLimitState()
		{
			Classes.Set("softLimitExceeded", SoftLimit is int limit && Value > limit);
		}

		public void Slider_OnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
		{
			if(e.Property == Slider.ValueProperty && e.NewValue is double value && sender is Slider slider) {
				if(_isDragging && SoftLimit is int limit && value != limit) {
					double snapDistance = (slider.Maximum - slider.Minimum) * SoftLimitSnapRatio;
					if(Math.Abs(value - limit) <= snapDistance) {
						slider.Value = limit;
						return;
					}
				}

				double newIntegerValue = Math.Floor(value);
				if(newIntegerValue != (double)e.NewValue) {
					slider.Value = newIntegerValue;
				} else {
					slider.Value = Math.Ceiling(value);
				}
			}
		}
	}
}
