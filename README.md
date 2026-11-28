# ZumenSearch

[開発中] 不動産物件情報と募集・販売図面（マイソク・ファクトシート）PDFをローカル環境で管理する Windows デスクトップアプリケーション。

## 目的

1. 物件情報を募集図面・販売図面とともにローカル環境で一元的にデジタル管理する。自社管理物件だけでなく市場で流通する他社物件も含めて管理対象とし、物件検索、条件検索、貸主検索、宅地建物取引業者検索などを効率的に行える環境を提供する。
2. 不動産業務システムをモダンなWinUIによって開発・実装可能であることを実証するデモンストレーションを最低限の達成目標とする。ただし、単なるデモに留まらず、実際の不動産実務において利用可能なレベルの機能性、操作性、および利便性を備えることを目指す。
3. 将来的な不動産データの標準化および業界横断的なデータ連携を見据え、各種APIや通信プロトコルの相互運用性を検証するためのテストクライアントおよびリファレンス実装としての役割を担うことを想定する。

### 背景

1. 不動産の募集・販売図面は従来の紙（マイソク・ファクトシート）からPDFファイル形式で流通・取得することが多くなった。しかし、それら他社もの含めた流通情報を図面（PDF）込みでデジタルで管理するツールの存在が欠けている。もともと日本の不動産業務に関するツールはアプリストアを見てもまったく存在していない。
2. 日本において、不動産業の基幹業務を支えるソフトウェアやシステムは、少数のベンダーが提供する商用業務アプリケーションにほぼ限定されている。
Webベースのクラウド型システムは、場所を問わず利用できる利便性を備えている一方で、ネイティブアプリケーションと比較すると、機能性、パフォーマンス、OSとの親和性を考慮したUI/UX、などの面で一定の制約を抱えている。またセキュリティの問題はクラウド型システムの利用においては重要な課題となる。
他方、ローカル環境で動作する既存のデスクトップ型不動産業務システムの多くは、依然としてWindows Formsなど旧来の技術を採用したままであり、後継技術であるWPF、現在のMicrosoftが推進する最新のWindowsネイティブUIフレームワークであるWinUIへの刷新や再構築は、ほとんど行われていないのが実情。
3. 現在のところ、[米国のRESO](https://note.com/torum/n/n7460f48b170f)などと異なり、日本の不動産物件データのドキュメントやAPI・プロトコルの仕様標準化の動きは無い。しかし将来的に仕様を検討する際に相互運用性の検証などの為にクライアント側とサーバー側のそれぞれテスト用のシステムが必要となる。仕様が策定された際には「リファレンス実装」も必要となる。

## 技術的設計方針

- Windows App SDK（WinUI3）を使ったモダンUI。
- MVVM (Model-View-ViewModel) アーキテクチャパターンを使い、XAMLのUIレイヤーとドメインロジックの分離・疎結合化。
- Generic Hostによるライフサイクル管理とDependency Injection（依存関係注入）。
- Clean Architecture に基づく責務分離を意識したレイヤー構成。
- DDD (Domain-Driven Design：ドメイン駆動設計) - ドメイン知識をベースにドメイン駆動設計。
- RDBMSとしてはSQLiteを利用し、将来的にWebAPIを介してのクライアント・サーバー3層構成に移行する際はローカルキャシュとして扱う。
- Native AOTによるコンパイルに対応し、起動速度の高速化とメモリフットプリントの最小化。
- 単体実行形式に加え、MSIX等のストア公開可能なパッケージ形式にも対応。
- 住所・所在地等はデジタル庁が提供する「アドレス・ベースレジストリ」のデータを活用し、ドリルダウン形式で選択して住所を登録することで原理的に表記揺れが起きないようにする。
- MSTest と Microsoft.Testing.Platform　による自動テスト

### プロジェクト構成

アプリケーションは現時点で単一プロジェクト構成。アーキテクチャ上は Clean Architecture と DDD を採用し、責務を次の領域に分離：

- `Application`：ユースケース、サービス、検索条件、処理結果
- `Domain`：エンティティ、列挙型、値オブジェクト
- `Infrastructure`：SQLite データアクセス、設定、住所・交通データ、プラットフォーム処理
- `Presentation`：View (XAML)、ViewModel、検索画面、編集ウィンドウ、ダイアログ、ナビゲーション
- `ZumenSearch.Tests`：MSTest プロジェクト
- `Assets` と `Data`：実行時のパスを維持するため既定の場所に配置。

主な業務分野：
* **賃貸**（Rent）
- 賃貸住居用（Residentials）
- 賃貸事業用（Commercials）
- 賃貸駐車場（Parkings）
- 貸主（Lessors）
* **売買**（Sale）
- 売買住居用（Residentials）
- 売買事業・投資用（Commercials）
* **宅建業者**（Brokers）

### データ管理

SQLite を使用し、物件データとは別に住所・鉄道路線等のマスターデータを保持。

- アプリケーション設定：`%LOCALAPPDATA%\torum\ZumenSearch`
- 写真・PDF・サムネイル等の Blob データ：アプリケーションデータフォルダー配下
- 住所マスター：デジタル庁「アドレス・ベースレジストリ」を基にしたローカル SQLite データ
- 鉄道路線・駅マスター：ローカル SQLite データ

MSIX で実行する場合は、アプリケーションデータフォルダーをパッケージの LocalFolder に切り替え。

### 必要環境

- Windows 10 バージョン 1809（ビルド 17763）以降
- Visual Studio 2026 または .NET 11 SDK
- Windows App SDK の実行時要件を満たす環境
- 対応アーキテクチャ：x86、x64、ARM64

Visual Studio から `Src\ZumenSearch.slnx` を開き、`ZumenSearch` プロジェクトを起動。

### ビルドとテスト

```powershell
# アプリケーションをビルド
dotnet build Src\ZumenSearch.slnx

# テストプロジェクトを実行
dotnet test ZumenSearch.Tests\ZumenSearch.Tests.csproj
```

### データベース スキーマ仕様

HTML 形式の仕様書は `Docs` ディレクトリ内。

- [仕様書インデックスページ](Docs/index.html)
- [共通物件項目](Docs/common-property-spec.html)
- [賃貸住居用](Docs/rent-residentials-spec.html)
- [賃貸事業用](Docs/rent-commercials-spec.html)
- [賃貸駐車場](Docs/rent-parkings-spec.html)
- [売買住居用](Docs/sale-residentials-spec.html)
- [売買事業・投資用](Docs/sale-commercials-spec.html)
- [共通人項目](Docs/common-person-spec.html)
- [貸主](Docs/rent-lessors-spec.html)
- [宅建業者](Docs/brokers-spec.html)
