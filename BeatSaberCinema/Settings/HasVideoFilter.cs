using System;
using System.Threading;
using System.Threading.Tasks;
using BetterSongList;
using BetterSongList.FilterModels;
using BetterSongList.Interfaces;
using static SelectLevelCategoryViewController;

namespace BeatSaberCinema
{
	public class HasVideoFilter : ITransformerPlugin, IFilter
	{
		public bool isReady => true;
		public string name => "Cinema";
		public bool visible => Plugin.Enabled && SettingsStore.Instance.PluginEnabled;

		public bool GetValueFor(BeatmapLevel level)
		{
			return VideoLoader.MapsWithVideo.TryGetValue(level.levelID, out _);
		}

		public Task Prepare(CancellationToken cancelToken)
		{
			return Task.CompletedTask;
		}

		public void ContextSwitch(LevelCategory levelCategory, BeatmapLevelPack? playlist)
		{
			//Not needed
		}

		public static bool TryRegister()
		{
			try
			{
				return FilterMethods.Register(new HasVideoFilter());
			}
			catch (Exception e)
			{
				Log.Warn($"Failed to register BetterSongList filter: {e.Message}");
				return false;
			}
		}
	}
}
