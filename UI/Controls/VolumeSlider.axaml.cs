using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Mesen.Localization;

namespace Mesen.Controls;

public class VolumeSlider : UserControl
{
	public static string WarningText => ResourceHelper.GetViewLabel(nameof(VolumeSlider), "lblVolumeWarning");

	public static readonly StyledProperty<int> ValueProperty = AvaloniaProperty.Register<VolumeSlider, int>(nameof(Value), 0, false, Avalonia.Data.BindingMode.TwoWay);
	public static readonly StyledProperty<bool> PlainValueProperty = AvaloniaProperty.Register<VolumeSlider, bool>(nameof(PlainValue));

	public int Value
	{
		get { return GetValue(ValueProperty); }
		set { SetValue(ValueProperty, value); }
	}

	public bool PlainValue
	{
		get { return GetValue(PlainValueProperty); }
		set { SetValue(PlainValueProperty, value); }
	}

	public VolumeSlider()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		AvaloniaXamlLoader.Load(this);
	}
}
