using System;
using System.ComponentModel.Composition;
using System.Windows;
using EventMapHpViewer.Models;
using EventMapHpViewer.Models.Settings;
using EventMapHpViewer.ViewModels;
using EventMapHpViewer.Views;
using Grabacr07.KanColleViewer.Composition;

namespace EventMapHpViewer
{
    [Export(typeof(IPlugin))]
    [Export(typeof(ITool))]
    [ExportMetadata("Guid", "101436F4-9308-4892-A88A-19EFBDF2ED5F")]
    [ExportMetadata("Title", title)]
    [ExportMetadata("Description", "Map HPを表示します。")]
    [ExportMetadata("Version", version)]
    [ExportMetadata("Author", "@veigr")]
    public class MapHpViewer : IPlugin, ITool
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
                MessageBox.Show($"MapHPViewer の設定の読み込みまたは移行に失敗しました。設定ファイルを確認してください。\n\n{ex.Message}",
                    title, MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
            this.toolVm = new ToolViewModel(new MapInfoProxy());
        }

        public string Name => "MapHP";

        // タブ表示するたびに new されてしまうが、今のところ new しないとマルチウィンドウで正常に表示されない
        object ITool.View => new ToolView { DataContext = this.toolVm };

    
    }
}
