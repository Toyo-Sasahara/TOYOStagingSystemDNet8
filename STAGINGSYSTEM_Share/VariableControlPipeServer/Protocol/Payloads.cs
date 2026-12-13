using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SasaLib.VariableControlPipeServer.Protocol
{
    /// <summary>メンバー名のみを指定する要求</summary>
    public sealed class MemberNameRequest
    {
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    }

    /// <summary>値設定要求</summary>
    public sealed class SetValueRequest
    {
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
        [JsonPropertyName("value")] public string Value { get; set; } = string.Empty;
    }

    /// <summary>メンバー 1 件の情報</summary>
    public sealed class MemberValueInfo
    {
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
        [JsonPropertyName("type")] public string TypeName { get; set; } = string.Empty;
        [JsonPropertyName("value")] public string Value { get; set; } = string.Empty;
        [JsonPropertyName("isProperty")] public bool IsProperty { get; set; }
        [JsonPropertyName("canWrite")] public bool CanWrite { get; set; }
    }

    /// <summary>全メンバー一覧応答</summary>
    public sealed class MemberListResponse
    {
        [JsonPropertyName("targetType")] public string TargetType { get; set; } = string.Empty;
        [JsonPropertyName("members")] public List<MemberValueInfo> Members { get; set; } = new();
    }

    /// <summary>ファイルパス指定要求</summary>
    public sealed class FilePathRequest
    {
        [JsonPropertyName("path")] public string Path { get; set; } = string.Empty;
    }

    /// <summary>MD5 ハッシュ応答</summary>
    public sealed class FileHashResponse
    {
        [JsonPropertyName("path")] public string Path { get; set; } = string.Empty;
        [JsonPropertyName("exists")] public bool Exists { get; set; }
        [JsonPropertyName("md5")] public string Md5 { get; set; } = string.Empty;
    }

    /// <summary>ファイルバージョン情報応答</summary>
    public sealed class FileVersionResponse
    {
        [JsonPropertyName("path")] public string Path { get; set; } = string.Empty;
        [JsonPropertyName("exists")] public bool Exists { get; set; }
        [JsonPropertyName("fileVersion")] public string FileVersion { get; set; } = string.Empty;
        [JsonPropertyName("productVersion")] public string ProductVersion { get; set; } = string.Empty;
        [JsonPropertyName("productName")] public string ProductName { get; set; } = string.Empty;
        [JsonPropertyName("description")] public string Description { get; set; } = string.Empty;
    }

    /// <summary>ファイルタイムスタンプ応答</summary>
    public sealed class FileTimeStampResponse
    {
        [JsonPropertyName("path")] public string Path { get; set; } = string.Empty;
        [JsonPropertyName("exists")] public bool Exists { get; set; }
        [JsonPropertyName("creation")] public DateTime CreationTime { get; set; }
        [JsonPropertyName("lastWrite")] public DateTime LastWriteTime { get; set; }
        [JsonPropertyName("lastAccess")] public DateTime LastAccessTime { get; set; }
    }

    /// <summary>サーバー側ユーザー情報応答</summary>
    public sealed class UserInformationResponse
    {
        [JsonPropertyName("userName")] public string UserName { get; set; } = string.Empty;
        [JsonPropertyName("domainName")] public string DomainName { get; set; } = string.Empty;
        [JsonPropertyName("domainUserFullName")] public string DomainUserFullName { get; set; } = string.Empty;
        [JsonPropertyName("machineName")] public string MachineName { get; set; } = string.Empty;
    }

    /// <summary>メッセージボックス表示要求</summary>
    public sealed class MessageBoxRequest
    {
        [JsonPropertyName("message")] public string Message { get; set; } = string.Empty;
        [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
        /// <summary>System.Windows.Forms.MessageBoxButtons の名称</summary>
        [JsonPropertyName("buttons")] public string Buttons { get; set; } = "OK";
        /// <summary>System.Windows.Forms.MessageBoxIcon の名称</summary>
        [JsonPropertyName("icon")] public string Icon { get; set; } = "Information";
        /// <summary>自動クローズ秒数（0 以下で無効）</summary>
        [JsonPropertyName("autoCloseSeconds")] public int AutoCloseSeconds { get; set; }
    }

    /// <summary>メッセージボックス表示結果</summary>
    public sealed class MessageBoxResponse
    {
        [JsonPropertyName("result")] public string DialogResult { get; set; } = string.Empty;
    }

    /// <summary>XML タグ更新要求</summary>
    public sealed class XmlTagUpdateRequest
    {
        [JsonPropertyName("path")] public string Path { get; set; } = string.Empty;
        [JsonPropertyName("currentElement")] public string CurrentElement { get; set; } = string.Empty;
        [JsonPropertyName("newElement")] public string NewElement { get; set; } = string.Empty;
        [JsonPropertyName("value")] public string Value { get; set; } = string.Empty;
    }

    /// <summary>インストール済みソフトウェア検索要求</summary>
    public sealed class InstalledSoftwareRequest
    {
        [JsonPropertyName("productName")] public string ProductName { get; set; } = string.Empty;
    }

    /// <summary>インストール済みソフトウェア 1 件</summary>
    public sealed class InstalledSoftwareInfo
    {
        [JsonPropertyName("productName")] public string ProductName { get; set; } = string.Empty;
        [JsonPropertyName("version")] public string Version { get; set; } = string.Empty;
    }

    /// <summary>インストール済みソフトウェア検索応答</summary>
    public sealed class InstalledSoftwareResponse
    {
        [JsonPropertyName("exactMatch")] public bool ExactMatch { get; set; }
        [JsonPropertyName("items")] public List<InstalledSoftwareInfo> Items { get; set; } = new();
    }

    /// <summary>単一文字列応答</summary>
    public sealed class StringValueResponse
    {
        [JsonPropertyName("value")] public string Value { get; set; } = string.Empty;
    }
}
