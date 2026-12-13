# SasaLibDNet8.VariableControlPipeServer

- Build IDE: Microsoft Visual Studio Professional 2026 (18.11.4)
- TargetFramework: net8.0-windows（WinForms / WPF 有効）
- RootNamespace: `SasaLib.VariableControlPipeServer`

## 概要

CAD アドイン（Inventor / AutoCAD / Vault / SolidWorks / RegistClient）が公開する設定オブジェクトの
フィールド／プロパティを、外部ツールからネットワーク越しに取得・変更するための通信ライブラリ。

旧 Named Pipe 実装を廃止し、本ライブラリ内で完結する独自 TCP ストリーム通信へ全面移行した
（NewStreamMode / StreamCommandExecutorClient / StreamCommandBridge は使用しない）。

## 構成

| フォルダ | 内容 |
|---|---|
| `CMDNAME.cs` | コマンド名定数、CAD 種別ごとの既定ポート（`VariableControlPorts`） |
| `Protocol/` | `StreamFrame`（フレーミング）、`StreamRequest` / `StreamResponse`、`Payloads`（型付き DTO） |
| `サーバー/` | `VariableControlStreamServer`（TcpListener）、`CommandHandler`（ディスパッチ）、`MemberAccessor`（リフレクション）、`AutoCloseMessageBoxForm` |
| `クライアント/` | `VariableControlStreamClient`（型付き API）、`CadUsedList_Control`（ホスト利用状況 UI） |

## プロトコル

- トランスポート: TCP、1 接続につき Request 1 件 → Response 1 件で切断
- フレーム: 4 バイト長さプレフィックス（BigEndian）＋ UTF-8 JSON 本文（最大 16 MB）
- `StreamRequest`: `Id` / `HandShake` / `Command` / `Payload`（JSON 文字列）
- `StreamResponse`: `Id` / `Command` / `Success` / `Error` / `Payload`
- サーバーは `HandShake` 不一致・`Id` 不一致・未知コマンドを `Success=false` で返す
- シリアライズは `System.Text.Json`

### 既定ポート／ハンドシェイク

| CAD | ポート | HandShake |
|---|---|---|
| Inventor | 12348 | CMDINV |
| AutoCad | 12349 | CMDACAD |
| AutodeskVault | 12350 | CMDVLT |
| SolidWorks | 12351 | CMDSW |
| RegistClient | 12352 | CMDREG |

設定ファイル等で上書き可能。`VariableControlPorts.FromName(string)` で名称から既定ポートを解決できる。

### コマンド一覧（`CMDNAME`）

Ping / StartUpDateTime / GetValue / SetValue / ListAllValue /
CheckFileHash（MD5）/ GetVersionInfo / GetFileTimeStamp /
GetCurrentUserInformation / WinFormMessageBox / CadMessageBox /
XmlFileTagUpdate / GetInstalledSoftwareVersion（MSI）

## 使用例

### サーバー（CAD アドイン側）

```csharp
var server = new VariableControlStreamServer(
	targetObject: CommitConfig.Config,
	port: VariableControlPorts.Inventor,
	handShake: "CMDINV",
	cadMessageBox: PipeServerUserMsgBoxShow,
	log: logSystem.WriteLine,
	listenAddress: IPAddress.Any);
server.Start();
// 終了時
server.Dispose();
```

### クライアント（外部ツール側）

```csharp
var client = new VariableControlStreamClient("MPC01", VariableControlPorts.Inventor, "CMDINV") { TimeoutMs = 1500 };
if (await client.PingAsync())
{
	var v = await client.GetValueAsync("UseTOYOopenDialogMode");
	await client.SetValueAsync("UseTOYOopenDialogMode", "true");
	var all = await client.ListAllValuesAsync();
}
```

`PingAsync` は到達不能・ハンドシェイク不一致でも例外を投げず `false` を返す。
その他の API は失敗時に `VariableControlException`（サーバー側エラー）または `TimeoutException` / `SocketException` を送出する。

## テスト

`InventorTOYOaddInCommitDNet8\SmokeTest` にローカル疎通テスト（同一プロセスでサーバー起動 → クライアント呼び出し）がある。
Ping / GetValue / SetValue（プロパティ・フィールド）/ ListAllValues / ユーザー名 / MD5 / 未知メンバーエラー /
ハンドシェイク不一致 / サーバー未起動 を検証済み。

## 変更履歴

### 2025-12 TCP ストリーム通信へ移行
- Named Pipe ベースの実装を削除し、`Protocol` / `サーバー` / `クライアント` を新規作成
- `CadUsedList_Control` を `VariableControlStreamClient` 利用へ全面書き換え（`InventorPort` / `InventorHandShake` 等のプロパティで接続先を指定）
- 旧リポジトリへのファイル Link をすべて除去し、本プロジェクト内で完結
