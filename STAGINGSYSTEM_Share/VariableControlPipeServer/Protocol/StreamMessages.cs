using System.Text.Json.Serialization;

namespace SasaLib.VariableControlPipeServer.Protocol
{
    /// <summary>
    /// クライアントからサーバーへ送信する要求メッセージ
    /// </summary>
    public sealed class StreamRequest
    {
        /// <summary>要求識別子（応答との対応付け用）</summary>
        [JsonPropertyName("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        /// <summary>ハンドシェイク文字列（サーバー側設定と一致する必要がある）</summary>
        [JsonPropertyName("handshake")]
        public string HandShake { get; set; } = string.Empty;

        /// <summary>コマンド名（CMDNAME 定数）</summary>
        [JsonPropertyName("command")]
        public string Command { get; set; } = string.Empty;

        /// <summary>コマンド固有のペイロード（JSON）</summary>
        [JsonPropertyName("payload")]
        public string Payload { get; set; } = string.Empty;
    }

    /// <summary>
    /// サーバーからクライアントへ返す応答メッセージ
    /// </summary>
    public sealed class StreamResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("command")]
        public string Command { get; set; } = string.Empty;

        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("error")]
        public string Error { get; set; } = string.Empty;

        /// <summary>コマンド固有の結果ペイロード（JSON）</summary>
        [JsonPropertyName("payload")]
        public string Payload { get; set; } = string.Empty;

        public static StreamResponse Ok(StreamRequest req, string payload = "")
            => new StreamResponse { Id = req?.Id ?? string.Empty, Command = req?.Command ?? string.Empty, Success = true, Payload = payload ?? string.Empty };

        public static StreamResponse Fail(StreamRequest req, string error)
            => new StreamResponse { Id = req?.Id ?? string.Empty, Command = req?.Command ?? string.Empty, Success = false, Error = error ?? string.Empty };
    }
}
