MapHP Plugin
================

KanColleViewer で、攻略中マップのHPと最低必要撃破回数を一覧表示するプラグインです

* イベント海域では、マップHPとゲージ破壊に最低限必要なボス撃破回数を表示します
* 通常海域では、必要なボス撃破回数と現時点での残り撃破回数を表示します
* ポップアップウィンドウで表示できます

![ツール画面](tools.jpg)


### インストール
* KanColleViewer 5.0.0 以降が必要です
* `EventMapHpViewer.dll` を KanColleViewer の `Plugins` ディレクトリに放り込んで下さい

### 設定ファイル
* 設定は `%LOCALAPPDATA%\grabacr.net\KanColleViewer\Plugins\MapHPViewer\Settings.xaml` に保存します。
* 新しい保存先に設定がない場合、旧 `%APPDATA%\cat-ears.net\MapHPViewer\Settings.xaml` を読み込んで移行します。旧ファイルは自動削除しません。
* 移行結果を確認した後、本体の「旧Verのデータを削除する」で旧 `%APPDATA%\cat-ears.net\MapHPViewer` フォルダーとその中のすべてのデータを削除できます。旧設定ファイルがあり、新しい設定ファイルがない場合は削除を中止します。
* 新しい設定を削除すると、旧ファイルが残っている場合は次回起動時に再び移行されます。

### ライセンス

* [The MIT License (MIT)](LICENSE)


### 使用ライブラリ

EventMapHpViewer が参照するプロジェクトおよび NuGet パッケージは以下のとおりです。

#### [KanColleViewer](https://github.com/Grabacr07/KanColleViewer)

> The MIT License (MIT)
> 
> Copyright (c) 2013 Grabacr07

* **ライセンス :** The MIT License (MIT)
* **ライセンス全文 :** [licenses/KanColleViewer.txt](licenses/KanColleViewer.txt)

#### [CommunityToolkit.Mvvm](https://www.nuget.org/packages/CommunityToolkit.Mvvm/8.4.2)

* **ライセンス :** The MIT License (MIT)
* **ライセンス全文 :** [The MIT License](https://licenses.nuget.org/MIT)

#### [Microsoft.Xaml.Behaviors.Wpf](https://www.nuget.org/packages/Microsoft.Xaml.Behaviors.Wpf/1.1.161)

* **ライセンス :** The MIT License (MIT)
* **ライセンス全文 :** [The MIT License](https://licenses.nuget.org/MIT)

#### [System.ComponentModel.Composition](https://www.nuget.org/packages/System.ComponentModel.Composition/11.0.1)

* **ライセンス :** The MIT License (MIT)
* **ライセンス全文 :** [The MIT License](https://licenses.nuget.org/MIT)

#### [System.Reactive](https://www.nuget.org/packages/System.Reactive/7.0.0)

* **ライセンス :** The MIT License (MIT)
* **ライセンス全文 :** [The MIT License](https://licenses.nuget.org/MIT)

#### [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json/13.0.4)

* **ライセンス :** The MIT License (MIT)
* **ライセンス全文 :** [The MIT License](https://licenses.nuget.org/MIT)
