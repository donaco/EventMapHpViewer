using System;
using System.ComponentModel.Composition;
using System.Windows;
using EventMapHpViewer.Globalization;
using EventMapHpViewer.Models;
using EventMapHpViewer.Models.Settings;
using EventMapHpViewer.ViewModels;
using EventMapHpViewer.Views;
using Grabacr07.KanColleViewer.Composition;

namespace EventMapHpViewer
{
    [Export(typeof(IPlugin))]
    [Export(typeof(ITool))]
    [Export(typeof(ILocalizedPluginInfo))]
    [ExportMetadata("Guid", "101436F4-9308-4892-A88A-19EFBDF2ED5F")]
    [ExportMetadata("Title", title)]
    [ExportMetadata("Description", "Map HPを表示します。")]
    [ExportMetadata("Version", version)]
    [ExportMetadata("Author", "@veigr")]
    public class MapHpViewer : IPlugin, ITool, ILocalizedPluginInfo
    {
        internal const string title = "MapHPViewer";
        internal const string version = PluginVersion.Value;
        private ToolViewModel toolVm;

        public void Initialize()
        {
            try
            {
                MapHpSettings.Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(ResourceService.Current["EventMap_SettingsLoadFailed"], ex.Message),
                    title, MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
            this.toolVm = new ToolViewModel(new MapInfoProxy());
        }

        public string Name => "MapHP";

        string ILocalizedPluginInfo.Title => title;

        string ILocalizedPluginInfo.Description => ResourceService.Current["EventMap_Description"];

        // タブ表示するたびに new されてしまうが、今のところ new しないとマルチウィンドウで正常に表示されない
        object ITool.View => new ToolView { DataContext = this.toolVm };

    
    }
}
