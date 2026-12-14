using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Apick.Api;

/// <summary>값 하나가 파트 하나가 되는 multipart 직렬화와 쿼리 평탄화. / Multipart serialization and query flattening.</summary>
internal sealed class FormBuilder
{
    private static readonly HashSet<string> Forbidden = new(StringComparer.Ordinal) { "__proto__", "prototype", "constructor" };

    private readonly string _boundary = "----apick" + Guid.NewGuid().ToString("N");
    private readonly MemoryStream _out = new();
    private readonly bool _typed;

    private FormBuilder(bool typed) => _typed = typed;

    public static FormBuilder Create(IDictionary<string, object?>? parameters, string endpoint)
    {
        var form = new FormBuilder(endpoint == "/rest/json_to_excel");
        if (parameters != null)
        {
            foreach (var pair in parameters) form.Visit(pair.Value, new List<string> { pair.Key });
        }
        return form;
    }

    public static List<KeyValuePair<string, string>> Flatten(IDictionary<string, object?> parameters)
    {
        var form = new FormBuilder(false);
        var sink = new List<KeyValuePair<string, string>>();
        foreach (var pair in parameters) form.Collect(pair.Value, new List<string> { pair.Key }, sink);
        return sink;
    }

    public HttpContent ToContent()
    {
        var bytes = Encoding.UTF8.GetBytes("--" + _boundary + "--\r\n");
        _out.Write(bytes, 0, bytes.Length);
        var content = new ByteArrayContent(_out.ToArray());
        content.Headers.TryAddWithoutValidation("Content-Type", "multipart/form-data; boundary=" + _boundary);
        return content;
    }

    internal static string Text(object? value)
    {
        switch (value)
        {
            case null: return "";
            case string s: return s;
            case bool b: return b ? "true" : "false";
            case IFormattable f: return f.ToString(null, CultureInfo.InvariantCulture);
            default: return value.ToString() ?? "";
        }
    }

    private static string NameOf(List<string> parts)
    {
        var b = new StringBuilder(parts[0]);
        for (var i = 1; i < parts.Count; i++) b.Append('[').Append(parts[i]).Append(']');
        return b.ToString();
    }

    private static string TypeNameOf(List<string> parts)
    {
        var b = new StringBuilder("__apick_type");
        foreach (var p in parts) b.Append('[').Append(p).Append(']');
        return b.ToString();
    }

    private static void Check(List<string> parts)
    {
        if (parts.Count > 12) throw new ArgumentException("Invalid form field path.");
        foreach (var p in parts)
        {
            if (Forbidden.Contains(p) || p.IndexOf('[') >= 0 || p.IndexOf(']') >= 0)
            {
                throw new ArgumentException("Invalid form field path.");
            }
        }
    }

    private static object? Normalize(object? value)
    {
        if (value is not JsonElement e) return value;
        switch (e.ValueKind)
        {
            case JsonValueKind.String: return e.GetString();
            case JsonValueKind.True: return true;
            case JsonValueKind.False: return false;
            case JsonValueKind.Number: return e.TryGetInt64(out var l) ? l : e.GetDouble();
            case JsonValueKind.Object:
                var map = new List<KeyValuePair<string, object?>>();
                foreach (var prop in e.EnumerateObject()) map.Add(new KeyValuePair<string, object?>(prop.Name, prop.Value));
                return map;
            case JsonValueKind.Array:
                var list = new List<object?>();
                foreach (var item in e.EnumerateArray()) list.Add(item);
                return list;
            default: return null;
        }
    }

    private static List<KeyValuePair<string, object?>>? AsMap(object? value)
    {
        if (value is null or string or byte[]) return null;
        if (value is IDictionary dictionary)
        {
            var result = new List<KeyValuePair<string, object?>>();
            foreach (DictionaryEntry entry in dictionary)
            {
                result.Add(new KeyValuePair<string, object?>(Convert.ToString(entry.Key, CultureInfo.InvariantCulture) ?? "", entry.Value));
            }
            return result;
        }
        if (value is IEnumerable<KeyValuePair<string, object?>> pairs) return new List<KeyValuePair<string, object?>>(pairs);
        return null;
    }

    private static List<object?>? AsList(object? value)
    {
        if (value is null or string or byte[] or ApickFile) return null;
        if (value is not IEnumerable sequence) return null;
        var result = new List<object?>();
        foreach (var item in sequence) result.Add(item);
        return result;
    }

    private void Visit(object? raw, List<string> parts)
    {
        Check(parts);
        var cell = _typed && parts[0] == "data_list";
        var value = Normalize(raw);
        if (value is null && !cell) return;
        if (value is ApickFile file)
        {
            WriteFile(NameOf(parts), file.FileName, file.ContentType, file.Bytes);
            return;
        }
        if (value is byte[] bytes)
        {
            WriteFile(NameOf(parts), "file", "application/octet-stream", bytes);
            return;
        }
        var map = AsMap(value);
        var list = map == null ? AsList(value) : null;
        var nonEmpty = (map != null && map.Count > 0) || (list != null && list.Count > 0);
        if (nonEmpty)
        {
            if (cell) WriteField(TypeNameOf(parts), list != null ? "array" : "object");
            if (map != null)
            {
                foreach (var pair in map) Visit(pair.Value, new List<string>(parts) { pair.Key });
            }
            else
            {
                for (var i = 0; i < list!.Count; i++) Visit(list[i], new List<string>(parts) { i.ToString(CultureInfo.InvariantCulture) });
            }
            return;
        }
        var container = map != null || list != null;
        if (cell && value is not string)
        {
            string type = value is null ? "null" : container ? (list != null ? "array" : "object")
                : value is bool ? "boolean" : IsNumber(value) ? "number" : "string";
            WriteField(TypeNameOf(parts), type);
        }
        if (!cell && container) return;
        WriteField(NameOf(parts), container ? "" : Text(value));
    }

    private static bool IsNumber(object value) =>
        value is sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal;

    private void Collect(object? raw, List<string> parts, List<KeyValuePair<string, string>> sink)
    {
        Check(parts);
        var value = Normalize(raw);
        if (value is null) return;
        var map = AsMap(value);
        if (map != null)
        {
            foreach (var pair in map) Collect(pair.Value, new List<string>(parts) { pair.Key }, sink);
            return;
        }
        var list = AsList(value);
        if (list != null)
        {
            for (var i = 0; i < list.Count; i++) Collect(list[i], new List<string>(parts) { i.ToString(CultureInfo.InvariantCulture) }, sink);
            return;
        }
        sink.Add(new KeyValuePair<string, string>(NameOf(parts), Text(value)));
    }

    private static string Escape(string value) =>
        value.Replace("\\", "\\\\").Replace("\"", "%22").Replace("\r", "").Replace("\n", "");

    private void Write(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        _out.Write(bytes, 0, bytes.Length);
    }

    private void WriteField(string name, string value)
    {
        Write("--" + _boundary + "\r\nContent-Disposition: form-data; name=\"" + Escape(name) + "\"\r\n\r\n");
        Write(value);
        Write("\r\n");
    }

    private void WriteFile(string name, string fileName, string contentType, byte[] bytes)
    {
        Write("--" + _boundary + "\r\nContent-Disposition: form-data; name=\"" + Escape(name) + "\"; filename=\""
              + Escape(fileName) + "\"\r\nContent-Type: " + contentType + "\r\n\r\n");
        _out.Write(bytes, 0, bytes.Length);
        Write("\r\n");
    }
}
