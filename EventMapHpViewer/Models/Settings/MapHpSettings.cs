using Kcv.EventMap.Settings;
using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace EventMapHpViewer.Models.Settings
{
    static class MapHpSettings
    {
        private static readonly string LegacyFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "cat-ears.net", "MapHPViewer", "Settings.xaml");

        private static readonly string LocalFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "grabacr.net", "KanColleViewer", "Plugins", "MapHPViewer", "Settings.xaml");

        private static readonly ISerializationProvider roamingProvider = new FileSettingsProvider(LocalFilePath, LegacyFilePath);

        public static void Load() => roamingProvider.Load();

        #region BossHpSettings

        public static SerializableProperty<string> BossSettings { get; }
            = new SerializableProperty<string>(GetKey(), roamingProvider) { AutoSave = true };

        public static SerializableProperty<bool> UseLocalBossSettings { get; }
            = new SerializableProperty<bool>(GetKey(), roamingProvider, false) { AutoSave = true };

        public static SerializableProperty<string> RemoteBossSettingsUrl { get; }
            = new SerializableProperty<string>(GetKey(), roamingProvider,
                "https://kctadilstorage.blob.core.windows.net/viewer/maphp/{mapId}/{rank}/{gaugeNum}.json"
                ) { AutoSave = true };

        #endregion

        private static string GetKey([CallerMemberName] string propertyName = "")
            => $"{nameof(MapHpSettings)}.{propertyName}";
    }
}
