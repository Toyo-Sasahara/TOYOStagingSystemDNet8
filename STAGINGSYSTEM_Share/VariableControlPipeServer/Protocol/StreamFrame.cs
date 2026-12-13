using System;
using System.Buffers.Binary;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SasaLib.VariableControlPipeServer.Protocol
{
    /// <summary>
    /// 4 バイト長プレフィックス（ビッグエンディアン）＋ UTF-8 JSON のフレーム入出力
    /// </summary>
    public static class StreamFrame
    {
        /// <summary>1 フレームの最大バイト数</summary>
        public const int MaxFrameLength = 16 * 1024 * 1024;

        /// <summary>共通の JSON シリアライズ設定</summary>
        public static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = false,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        /// <summary>オブジェクトを JSON 文字列へ変換する</summary>
        public static string ToJson<T>(T value) => JsonSerializer.Serialize(value, JsonOptions);

        /// <summary>JSON 文字列をオブジェクトへ変換する（空文字は default）</summary>
        public static T FromJson<T>(string json)
            => string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, JsonOptions);

        /// <summary>1 フレーム書き込み</summary>
        public static async Task WriteAsync<T>(Stream stream, T message, CancellationToken token = default)
        {
            var body = Encoding.UTF8.GetBytes(ToJson(message));
            if (body.Length > MaxFrameLength)
                throw new InvalidDataException($"フレーム長が上限を超えています: {body.Length}");

            var header = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(header, body.Length);
            await stream.WriteAsync(header, 0, 4, token).ConfigureAwait(false);
            await stream.WriteAsync(body, 0, body.Length, token).ConfigureAwait(false);
            await stream.FlushAsync(token).ConfigureAwait(false);
        }

        /// <summary>1 フレーム読み込み（切断時は default）</summary>
        public static async Task<T> ReadAsync<T>(Stream stream, CancellationToken token = default)
        {
            var header = new byte[4];
            if (!await ReadExactAsync(stream, header, 4, token).ConfigureAwait(false))
                return default;

            int length = BinaryPrimitives.ReadInt32BigEndian(header);
            if (length < 0 || length > MaxFrameLength)
                throw new InvalidDataException($"不正なフレーム長: {length}");

            var body = new byte[length];
            if (!await ReadExactAsync(stream, body, length, token).ConfigureAwait(false))
                return default;

            return FromJson<T>(Encoding.UTF8.GetString(body));
        }

        private static async Task<bool> ReadExactAsync(Stream stream, byte[] buffer, int count, CancellationToken token)
        {
            int offset = 0;
            while (offset < count)
            {
                int read = await stream.ReadAsync(buffer, offset, count - offset, token).ConfigureAwait(false);
                if (read <= 0) return false;
                offset += read;
            }
            return true;
        }
    }
}
