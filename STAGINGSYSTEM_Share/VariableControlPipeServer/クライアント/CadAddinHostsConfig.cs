using StreamCommandExecutorClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SasaLib.VariableControlPipeClient
{
    /// <summary>
    /// CAD アドイン制御対象ホスト一覧（TOYOADDINCADHOSTS.json）の取得・読込を行う
    /// </summary>
    public static class CadAddinHostsConfig
    {
        /// <summary>ホスト一覧 JSON ファイル名</summary>
        public const string FileName = "TOYOADDINCADHOSTS.json";

        /// <summary>ステージサーバー上のホスト一覧 JSON（C:\ProgramData\TOYOCOMMON\TOYOADDINCADHOSTS.json）</summary>
        public static string ServerFullFileName { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "TOYOCOMMON", FileName);

        /// <summary>ローカル PC 側のホスト一覧 JSON（C:\Users\Public\Documents\TOYOCOMMON\TOYOADDINCADHOSTS.json）</summary>
        public static string LocalFullFileName { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), "TOYOCOMMON", FileName);

        /// <summary>
        /// ホスト 1 件分の定義（ホスト名と利用者名）
        /// </summary>
        [JsonConverter(typeof(HostEntryJsonConverter))]
        public class HostEntry
        {
            /// <summary>制御対象ホスト名（またはIPアドレス）</summary>
            public string Host { get; set; } = "";

            /// <summary>利用者名（未設定時は空文字）</summary>
            public string User { get; set; } = "";

            /// <summary>表示用文字列（利用者名があれば "ホスト名 (利用者名)"）</summary>
            public string DisplayName => string.IsNullOrWhiteSpace(User) ? Host : $"{Host} ({User})";

            /// <inheritdoc/>
            public override string ToString() => DisplayName;
        }

        /// <summary>
        /// JSON ファイルのルート要素
        /// </summary>
        public class HostsRoot
        {
            /// <summary>制御対象ホスト一覧。要素は文字列（ホスト名のみ）または { "Host": "...", "User": "..." } 形式のどちらも可</summary>
            public List<HostEntry> Hosts { get; set; } = new List<HostEntry>();
        }

        /// <summary>
        /// Hosts 配列の要素を「文字列」「オブジェクト」どちらの形式でも読み込めるようにするコンバーター
        /// </summary>
        private class HostEntryJsonConverter : JsonConverter<HostEntry>
        {
            /// <inheritdoc/>
            public override HostEntry Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.String)
                {
                    return new HostEntry { Host = reader.GetString() ?? "" };
                }

                if (reader.TokenType == JsonTokenType.StartObject)
                {
                    var entry = new HostEntry();
                    while (reader.Read())
                    {
                        if (reader.TokenType == JsonTokenType.EndObject) break;
                        if (reader.TokenType != JsonTokenType.PropertyName) continue;

                        string propName = reader.GetString() ?? "";
                        reader.Read();
                        string value = reader.TokenType == JsonTokenType.String ? (reader.GetString() ?? "") : "";

                        if (string.Equals(propName, "Host", StringComparison.OrdinalIgnoreCase)) entry.Host = value;
                        else if (string.Equals(propName, "User", StringComparison.OrdinalIgnoreCase)) entry.User = value;
                        else if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.StartArray) reader.Skip();
                    }
                    return entry;
                }

                reader.Skip();
                return new HostEntry();
            }

            /// <inheritdoc/>
            public override void Write(Utf8JsonWriter writer, HostEntry value, JsonSerializerOptions options)
            {
                writer.WriteStartObject();
                writer.WriteString("Host", value.Host);
                writer.WriteString("User", value.User);
                writer.WriteEndObject();
            }
        }

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        /// <summary>
        /// ローカルの TOYOADDINCADHOSTS.json からホスト定義一覧（ホスト名＋利用者名）を読み込む。読込に失敗した場合は空のリストを返す
        /// </summary>
        /// <param name="WriteLine">ログ出力</param>
        /// <returns>ホスト定義一覧（ホスト名で重複除去済み）</returns>
        public static List<HostEntry> LoadEntries(Action<string> WriteLine = null)
        {
            try
            {
                if (!File.Exists(LocalFullFileName))
                {
                    WriteLine?.Invoke($"※CADアドインホスト一覧ファイル \"{LocalFullFileName}\" が存在しません");
                    return new List<HostEntry>();
                }

                string json = File.ReadAllText(LocalFullFileName);
                var root = JsonSerializer.Deserialize<HostsRoot>(json, _jsonOptions);

                var entries = new List<HostEntry>();
                if (root?.Hosts != null)
                {
                    foreach (HostEntry h in root.Hosts)
                    {
                        if (h == null || string.IsNullOrWhiteSpace(h.Host)) continue;
                        string name = h.Host.Trim();
                        if (entries.Exists(x => string.Equals(x.Host, name, StringComparison.OrdinalIgnoreCase))) continue;
                        entries.Add(new HostEntry { Host = name, User = (h.User ?? "").Trim() });
                    }
                }
                return entries;
            }
            catch (Exception ex)
            {
                WriteLine?.Invoke($"※CADアドインホスト一覧ファイル \"{LocalFullFileName}\" の読込に失敗しました {ex.Message}");
                return new List<HostEntry>();
            }
        }

        /// <summary>
        /// ローカルの TOYOADDINCADHOSTS.json からホスト名一覧を読み込む。読込に失敗した場合は空のリストを返す
        /// </summary>
        /// <param name="WriteLine">ログ出力</param>
        /// <returns>ホスト名一覧</returns>
        public static List<string> Load(Action<string> WriteLine = null)
        {
            return LoadEntries(WriteLine).ConvertAll(x => x.Host);
        }

        /// <summary>
        /// ホスト名に対応する利用者名を返す。見つからない場合は空文字
        /// </summary>
        /// <param name="host">ホスト名（またはIPアドレス）</param>
        /// <param name="WriteLine">ログ出力</param>
        /// <returns>利用者名</returns>
        public static string GetUserName(string host, Action<string> WriteLine = null)
        {
            if (string.IsNullOrWhiteSpace(host)) return "";
            string name = host.Trim();
            var entry = LoadEntries(WriteLine).Find(x => string.Equals(x.Host, name, StringComparison.OrdinalIgnoreCase));
            return entry?.User ?? "";
        }

        /// <summary>
        /// ステージサーバー上の TOYOADDINCADHOSTS.json をローカルへダウンロードする（CMD24 抽象化ストリーム通信）
        /// </summary>
        /// <param name="stageServerHost">ステージサーバーホスト名（コンフィグ XML の StageServerHost）</param>
        /// <param name="newStreamModeTcpPort">抽象化ストリーム通信の TCP ポート</param>
        /// <param name="WriteLine">ログ出力</param>
        /// <returns>true: 成功</returns>
        public static async Task<bool> DownloadAsync(string stageServerHost, int newStreamModeTcpPort, Action<string> WriteLine = null)
        {
            if (string.IsNullOrWhiteSpace(stageServerHost))
            {
                WriteLine?.Invoke("※CADアドインホスト一覧のダウンロードを中止しました。StageServerHost が未設定です");
                return false;
            }

            try
            {
                string folder = Path.GetDirectoryName(LocalFullFileName);
                if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder)) Directory.CreateDirectory(folder);

                var (isError, errorMsg) = await CMD24_ServerControl_FileRecv_Client.ExecuteAsync(
                    new ServerInfo(serverName: stageServerHost, tcpPort: newStreamModeTcpPort),
                    ServerFullFileName, LocalFullFileName, WriteLine
                ).ConfigureAwait(false);

                if (isError)
                {
                    WriteLine?.Invoke($"※CADアドインホスト一覧 {stageServerHost}:\"{ServerFullFileName}\" のダウンロードに失敗しました {errorMsg}");
                    return false;
                }

                WriteLine?.Invoke($"■CADアドインホスト一覧 {stageServerHost}:\"{ServerFullFileName}\" を \"{LocalFullFileName}\" へダウンロードしました");
                return true;
            }
            catch (Exception ex)
            {
                WriteLine?.Invoke($"※CADアドインホスト一覧 {stageServerHost}:\"{ServerFullFileName}\" のダウンロードで例外が発生しました {ex.Message}");
                return false;
            }
        }
    }
}
