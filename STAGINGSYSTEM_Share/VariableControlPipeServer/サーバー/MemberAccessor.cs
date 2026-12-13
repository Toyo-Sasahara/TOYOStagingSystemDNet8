using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using SasaLib.VariableControlPipeServer.Protocol;

namespace SasaLib.VariableControlPipeServer.Server
{
    /// <summary>
    /// 対象オブジェクトの公開フィールド／プロパティをリフレクションで取得・設定・列挙する
    /// </summary>
    public static class MemberAccessor
    {
        private const BindingFlags Flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy;

        /// <summary>メンバー値を取得する</summary>
        public static MemberValueInfo Get(object target, string name)
        {
            var type = target as Type ?? target.GetType();
            var instance = target is Type ? null : target;

            var prop = type.GetProperty(name, Flags);
            if (prop != null)
            {
                return new MemberValueInfo
                {
                    Name = prop.Name,
                    TypeName = prop.PropertyType.FullName,
                    Value = ToText(prop.CanRead ? prop.GetValue(instance) : null),
                    IsProperty = true,
                    CanWrite = prop.CanWrite,
                };
            }

            var field = type.GetField(name, Flags);
            if (field != null)
            {
                return new MemberValueInfo
                {
                    Name = field.Name,
                    TypeName = field.FieldType.FullName,
                    Value = ToText(field.GetValue(instance)),
                    IsProperty = false,
                    CanWrite = !field.IsInitOnly && !field.IsLiteral,
                };
            }

            throw new MissingMemberException(type.FullName, name);
        }

        /// <summary>メンバー値を設定し、設定後の値を返す</summary>
        public static MemberValueInfo Set(object target, string name, string text)
        {
            var type = target as Type ?? target.GetType();
            var instance = target is Type ? null : target;

            var prop = type.GetProperty(name, Flags);
            if (prop != null)
            {
                if (!prop.CanWrite) throw new InvalidOperationException($"書き込み不可のプロパティです: {name}");
                prop.SetValue(instance, ConvertFromText(text, prop.PropertyType));
                return Get(target, name);
            }

            var field = type.GetField(name, Flags);
            if (field != null)
            {
                if (field.IsInitOnly || field.IsLiteral) throw new InvalidOperationException($"書き込み不可のフィールドです: {name}");
                field.SetValue(instance, ConvertFromText(text, field.FieldType));
                return Get(target, name);
            }

            throw new MissingMemberException(type.FullName, name);
        }

        /// <summary>全メンバーを列挙する</summary>
        public static MemberListResponse List(object target)
        {
            var type = target as Type ?? target.GetType();
            var result = new MemberListResponse { TargetType = type.FullName };

            foreach (var field in type.GetFields(Flags).OrderBy(f => f.Name))
            {
                try { result.Members.Add(Get(target, field.Name)); }
                catch (Exception ex) { result.Members.Add(new MemberValueInfo { Name = field.Name, TypeName = field.FieldType.FullName, Value = $"<error: {ex.Message}>" }); }
            }
            foreach (var prop in type.GetProperties(Flags).Where(p => p.GetIndexParameters().Length == 0).OrderBy(p => p.Name))
            {
                try { result.Members.Add(Get(target, prop.Name)); }
                catch (Exception ex) { result.Members.Add(new MemberValueInfo { Name = prop.Name, TypeName = prop.PropertyType.FullName, Value = $"<error: {ex.Message}>", IsProperty = true }); }
            }
            return result;
        }

        /// <summary>文字列を対象型へ変換する</summary>
        public static object ConvertFromText(string text, Type targetType)
        {
            var underlying = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (text == null) return null;
            if (underlying == typeof(string)) return text;
            if (underlying.IsEnum) return Enum.Parse(underlying, text, true);
            if (underlying == typeof(bool)) return bool.Parse(text.Trim());
            if (underlying == typeof(DateTime)) return DateTime.Parse(text.Trim());
            if (underlying == typeof(Guid)) return Guid.Parse(text.Trim());
            if (underlying.IsPrimitive || underlying == typeof(decimal))
                return Convert.ChangeType(text.Trim(), underlying, System.Globalization.CultureInfo.InvariantCulture);

            var converter = TypeDescriptor.GetConverter(underlying);
            if (converter != null && converter.CanConvertFrom(typeof(string)))
            {
                try { return converter.ConvertFromInvariantString(text); }
                catch { /* JSON へフォールバック */ }
            }

            return JsonSerializer.Deserialize(text, underlying, StreamFrame.JsonOptions);
        }

        /// <summary>値を文字列へ変換する</summary>
        public static string ToText(object value)
        {
            if (value == null) return string.Empty;
            var type = value.GetType();
            if (type == typeof(string) || type.IsPrimitive || type.IsEnum || type == typeof(decimal) || type == typeof(Guid))
                return Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
            if (value is DateTime dt) return dt.ToString("o");

            try { return JsonSerializer.Serialize(value, type, StreamFrame.JsonOptions); }
            catch { return value.ToString(); }
        }
    }
}
