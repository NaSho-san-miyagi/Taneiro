# Taneiro

**自分の学びを、自分のかたちに。**

Taneiro（タネイロ）は、ユーザーが自由に学習内容を登録し、自分のペースで学習・復習できることを目指したWindows向けデスクトップ学習アプリケーションです。

現在は開発中のアルファ版であり、基本的な画面構成と学習セット管理機能を実装しています。

---

## 1. プロジェクト概要

| 項目         | 内容                                |
| ---------- | --------------------------------- |
| プロジェクト名    | Taneiro                           |
| 対象OS       | Windows 10 / Windows 11（動作環境は要検証） |
| アプリケーション形式 | Windowsデスクトップアプリ                  |
| 開発言語       | C#                                |
| フレームワーク    | .NET 10                           |
| UI         | WPF                               |
| アーキテクチャ    | MVVM / レイヤードアーキテクチャ               |
| データベース     | SQLite                            |
| ORM        | Entity Framework Core             |
| ライセンス      | 未定                                |
| 開発状況       | Alpha                             |

## 2. 主なコンセプト

Taneiroは、特定の教科や学習分野に限定しない学習管理アプリケーションを目指しています。

- ユーザーが自由に学習セットを作成できる
- 学習内容を自分で登録・管理できる
- 学習分野を自由に設定できる
- オフライン環境でも利用できる設計
- シンプルで使いやすいUI
- ライトテーマ・ダークテーマに対応
- 将来的なAI機能やクラウド機能の拡張を想定

## 3. 現在の実装状況

### 完了

- プロジェクト基盤の構築
- MVVMアーキテクチャの導入
- DI（依存性注入）の導入
- 画面遷移機能
- サイドバーの展開・折りたたみ
- ライトテーマ・ダークテーマ切り替え
- SQLiteデータベース基盤
- Entity Framework Coreの導入
- Repositoryパターンの導入
- 学習セットの新規作成
- 学習セットの一覧表示
- 学習セットの編集・削除
- 自動テストの導入

### 開発予定

- 学習セットのカテゴリ管理
- 学習設定の拡張
- 問題の登録・編集
- 一問一答形式
- 選択問題形式
- 正誤問題形式
- 学習・採点機能
- 学習履歴・復習機能
- 学習分析・統計
- データのインポート・エクスポート
- アップデート機能
- 将来的なAI機能

※開発状況は変更される場合があります。

## 4. 技術スタック

| 分類        | 技術                           |
| --------- | ---------------------------- |
| 言語        | C#                           |
| フレームワーク   | .NET 10                      |
| UI        | WPF                          |
| MVVM      | CommunityToolkit.Mvvm        |
| DI・ホスティング | Microsoft.Extensions.Hosting |
| ログ        | Microsoft.Extensions.Logging |
| データベース    | SQLite                       |
| ORM       | Entity Framework Core        |
| テスト       | xUnit                        |
| バージョン管理   | Git / GitHub                 |

## 5. アーキテクチャ

Taneiroでは、責務を分離するためにレイヤードアーキテクチャを採用しています。

```text
Taneiro
│
├── src
│   ├── Taneiro.App
│   │   └── Presentation Layer
│   │
│   ├── Taneiro.Application
│   │   └── Application Layer
│   │
│   ├── Taneiro.Domain
│   │   └── Domain Layer
│   │
│   └── Taneiro.Infrastructure
│       └── Infrastructure Layer
│
├── tests
│   ├── Taneiro.Domain.Tests
│   ├── Taneiro.Application.Tests
│   └── Taneiro.Infrastructure.Tests
│
├── docs
└── installer
```

### 各レイヤーの役割

- **App**：画面表示、ViewModel、ユーザー操作
- **Application**：ユースケース、入力検証、Repositoryインターフェース
- **Domain**：エンティティ、値オブジェクト、ビジネスルール
- **Infrastructure**：SQLite、Entity Framework Core、Repository実装

Domain層は他のレイヤーに依存しない構造とします。

## 6. データ保存

初期版ではSQLiteを使用し、ローカルPC内にデータを保存します。

データベース保存先：

```text
%LOCALAPPDATA%\Taneiro\taneiro.db
```

将来的には、クラウド同期やオンライン機能への拡張を検討しています。

## 7. 開発環境

主な開発ツール：

- Visual Studio
- Antigravity
- GitHub Desktop
- GitHub Copilot

開発では、設計・実装・レビュー・テストを段階的に行い、品質を確認しながら機能を追加します。

## 8. バージョン管理

現在の開発基準バージョン：

**v0.1.0-alpha**

初回開発基準点はPhase 3-3完了時点です。

今後は機能追加や品質改善に応じてバージョンを更新します。

## 9. 今後の配布予定

将来的に以下の配布形式を予定しています。

- Windowsインストーラー版
- ポータブル版

現在は開発段階であり、一般ユーザー向けの正式配布は行っていません。

## 10. ライセンス・利用条件

ライセンスおよび利用条件は現在検討中です。

正式に決定するまでは、無断での再配布・商用利用・改変版の公開を許可するものではありません。

---

**Taneiro — 自分の学びを、自分のかたちに。**
