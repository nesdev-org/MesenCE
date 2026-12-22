using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace Mesen.Config
{
	public partial class HistoryViewerConfig : BaseWindowConfig<HistoryViewerConfig>
	{
		[ObservableProperty][MinMax(0, AudioConfig.MaxVolume)] public partial int Volume { get; set; } = 100;
	}
}
