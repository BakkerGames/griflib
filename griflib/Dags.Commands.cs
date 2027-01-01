using griflib.Models;
using System.Globalization;
using System.Text;
using static GrifLib.Common;

namespace GrifLib;

public partial class Dags
{
    private static void Exec_Abs(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var long1 = GetNumberValue(p[0].Value);
        if (long1 < 0)
        {
            long1 = -long1;
        }
        result.Add(new GrifMessage(MessageType.Internal, long1.ToString()));
    }

    private static void Exec_Add(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        var longAnswer = long1 + long2;
        result.Add(new GrifMessage(MessageType.Internal, longAnswer.ToString()));
    }

    private static void Exec_AddList(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        AddListItem(grod, script, p[0].Value, p[1].Value);
    }

    private static void Exec_AddTo(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(GetGlobalOrLocal(grod, script, p[0].Value, true));
        var long2 = GetNumberValue(p[1].Value);
        var longAnswer = long1 + long2;
        SetGlobalOrLocal(grod, script, p[0].Value, longAnswer.ToString());
    }

    private static void Exec_BitwiseAnd(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        if (long1 < 0 || long2 < 0)
        {
            throw new SystemException($"{BITWISEAND_TOKEN}{long1},{long2}): Parameters cannot be negative");
        }
        var longAnswer = long1 & long2;
        result.Add(new GrifMessage(MessageType.Internal, longAnswer.ToString()));
    }

    private static void Exec_BitwiseOr(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        if (long1 < 0 || long2 < 0)
        {
            throw new SystemException($"{BITWISEOR_TOKEN}{long1},{long2}): Parameters cannot be negative");
        }
        var longAnswer = long1 | long2;
        result.Add(new GrifMessage(MessageType.Internal, longAnswer.ToString()));
    }

    private static void Exec_BitwiseXor(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        if (long1 < 0 || long2 < 0)
        {
            throw new SystemException($"{BITWISEXOR_TOKEN}{long1},{long2}): Parameters cannot be negative");
        }
        var longAnswer = long1 ^ long2;
        result.Add(new GrifMessage(MessageType.Internal, longAnswer.ToString()));
    }

    private static void Exec_Break(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        script.BreakFlag = true;
    }

    private static void Exec_ClearArray(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        ClearArray(grod, script, p[0].Value);
    }

    private static void Exec_ClearBit(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        if (long1 < 0 || long2 < 0 || long2 > 30)
        {
            throw new SystemException($"{CLEARBIT_TOKEN}{long1},{long2}): Invalid parameters");
        }
        var longAnswer = long1 & (long.MaxValue - (long)Math.Pow(2, long2));
        result.Add(new GrifMessage(MessageType.Internal, longAnswer.ToString()));
    }

    private static void Exec_ClearList(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{CLEARLIST_TOKEN}): List name cannot be blank");
        }
        SetGlobalOrLocal(grod, script, p[0].Value, NULL);
    }

    private static void Exec_Comment(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        // Ignore comments
    }

    private static void Exec_Concat(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        // don't need to check parameter count
        StringBuilder sb = new();
        foreach (var item in p)
        {
            sb.Append(item.Value);
        }
        if (sb.Length > 0)
        {
            result.Add(new GrifMessage(MessageType.Internal, sb.ToString()));
        }
    }

    private static void Exec_Contains(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        if (p[0].Value.Length == 0 || p[1].Value.Length == 0)
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
        result.Add(new GrifMessage(MessageType.Internal, TrueFalse(p[0].Value.Contains(p[1].Value, OIC))));
    }

    private static void Exec_Continue(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        script.ContinueFlag = true;
    }

    private static void Exec_DateTime(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParmeterCountBetween(p, 1, 2);
        try
        {
            if (p.Count == 2)
            {
                if (p[1].Value.Equals("UTC", OIC))
                {
                    var dt = DateTime.UtcNow.ToString(p[0].Value, CultureInfo.InvariantCulture);
                    result.Add(new GrifMessage(MessageType.Internal, dt, "UTC"));
                }
                else
                {
                    throw new SystemException($"{DATETIME_TOKEN}): Unknown time zone parameter {p[1].Value}");
                }
            }
            else
            {
                var dt = DateTime.Now.ToString(p[0].Value, CultureInfo.InvariantCulture);
                var tz = DateTime.Now.ToString("O")[^6..]; // Get the timezone from the roundtrip format
                result.Add(new GrifMessage(MessageType.Internal, dt, tz));
            }
        }
        catch (Exception)
        {
            throw new SystemException($"{DATETIME_TOKEN}): Error converting date format {p[0].Value}");
        }
    }

    private static void Exec_Debug(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterAtLeastOne(p);
        var debugValue = "";
        foreach (var item in p)
        {
            debugValue += item.Value;
        }
        AddDebugMessage(grod, result, debugValue);
    }

    private static void Exec_DefMap(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 3);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{DEFMAP_TOKEN}): Map name cannot be blank");
        }
        var key = p[0].Value;
        var height = GetNumberValue(p[1].Value);
        var width = GetNumberValue(p[2].Value);
        if (height <= 0 || width <= 0)
        {
            throw new SystemException($"Map dimensions must be positive: {key}: {height},{width}");
        }
        var oldKeys = grod.Keys($"{key}{MAP_ROW_MIDFIX}", true, false);
        foreach (var oldKey in oldKeys)
        {
            grod.Remove($"{key}{MAP_ROW_MIDFIX}{oldKey}", false);
        }
        grod.Set($"{key}{MAP_HEIGHT_SUFFIX}", height);
        grod.Set($"{key}{MAP_WIDTH_SUFFIX}", width);
        var row = new StringBuilder();
        for (int x = 0; x < width; x++)
        {
            if (x > 0) row.Append(',');
            row.Append('0');
        }
        for (int y = 0; y < height; y++)
        {
            var itemKey = $"{key}{MAP_ROW_MIDFIX}{y}";
            grod.Set(itemKey, row.ToString());
        }
    }

    private static void Exec_Div(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        if (long2 == 0)
        {
            throw new SystemException($"{DIV_TOKEN}): Division by zero is not allowed.");
        }
        long1 /= long2;
        result.Add(new GrifMessage(MessageType.Internal, long1.ToString()));
    }

    private static void Exec_DivTo(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(GetGlobalOrLocal(grod, script, p[0].Value, true));
        var long2 = GetNumberValue(p[1].Value);
        if (long2 == 0)
        {
            throw new SystemException($"{DIVTO_TOKEN}): Division by zero is not allowed.");
        }
        long1 /= long2;
        SetGlobalOrLocal(grod, script, p[0].Value, long1.ToString());
    }

    private static void Exec_Equals(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var isNull0 = IsNull(p[0].Value);
        var isNull1 = IsNull(p[1].Value);
        if (isNull0 && isNull1)
        {
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
        else if (isNull0 || isNull1)
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
        else if (string.Compare(p[0].Value, p[1].Value, OIC) == 0)
        {
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
        else if (long.TryParse(p[0].Value, out long long1) && long.TryParse(p[1].Value, out long long2))
        {
            result.Add(new GrifMessage(MessageType.Internal, TrueFalse(long1 == long2)));
        }
        else
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
    }

    private static void Exec_Exec(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var value = p[0].Value;
        result.AddRange(Process(grod, value));
    }

    private static void Exec_Flipbit(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        if (long1 < 0 || long2 < 0 || long2 > 30)
        {
            throw new SystemException($"{FLIPBIT_TOKEN}{long1},{long2}): Invalid parameters");
        }
        var longAnswer = long1 ^ (long)Math.Pow(2, long2);
        result.Add(new GrifMessage(MessageType.Internal, longAnswer.ToString()));
    }

    private static void Exec_For(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 3);
        HandleFor(grod, script, p, result);
    }

    private static void Exec_ForEachKey(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        if (p.Count != 2 && p.Count != 3)
        {
            CheckParameterCount(p, 3);
        }
        HandleForEachKey(grod, script, p, result);
    }

    private static void Exec_ForEachList(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        HandleForEachList(grod, script, p, result);
    }

    private static void Exec_Format(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterAtLeastOne(p);
        var value = p[0].Value;
        for (int i = 1; i < p.Count; i++)
        {
            value = value.Replace($"{{{i - 1}}}", p[i].Value); // {0} = p[1]
        }
        result.Add(new GrifMessage(MessageType.Internal, value));
    }

    private static void Exec_FromBinary(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        try
        {
            var long1 = Convert.ToInt64(p[0].Value, 2);
            result.Add(new GrifMessage(MessageType.Internal, long1.ToString()));
        }
        catch (Exception)
        {
            throw new SystemException($"{FROMBINARY_TOKEN}{p[0].Value}): Invalid binary string");
        }
    }

    private static void Exec_FromHex(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        try
        {
            var long1 = Convert.ToInt64(p[0].Value, 16);
            var value = long1.ToString();
            result.Add(new GrifMessage(MessageType.Internal, value));
        }
        catch (Exception)
        {
            throw new SystemException($"{FROMHEX_TOKEN}{p[0].Value}): Invalid hex string");
        }
    }

    private static void Exec_Get(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var value = GetGlobalOrLocal(grod, script, p[0].Value, true);
        result.Add(new GrifMessage(MessageType.Internal, value));
    }

    private static void Exec_GetArray(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 3);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{GETARRAY_TOKEN}): Array name cannot be blank");
        }
        var long1 = GetNumberValue(p[1].Value);
        var long2 = GetNumberValue(p[2].Value);
        var value = GetArrayItem(grod, script, p[0].Value, long1, long2);
        result.Add(new GrifMessage(MessageType.Internal, value));
    }

    private static void Exec_GetBit(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        if (long1 < 0 || long2 < 0 || long2 > 30)
        {
            throw new SystemException($"{GETBIT_TOKEN}{long1},{long2}): Invalid parameters");
        }
        var longAnswer = long1 & (long)Math.Pow(2, long2);
        if (longAnswer != 0)
        {
            longAnswer = 1;
        }
        result.Add(new GrifMessage(MessageType.Internal, longAnswer.ToString()));
    }

    private static void Exec_GetChar(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var int1 = (int)GetNumberValue(p[1].Value);
        if (int1 < 0)
        {
            throw new SystemException($"{GETCHAR_TOKEN}): Index out of range");
        }
        var value = p[0].Value;
        if (IsNull(value))
        {
            value = "";
        }
        if (int1 >= value.Length)
        {
            result.Add(new GrifMessage(MessageType.Internal, " "));
        }
        else
        {
            var valueChar = p[0].Value.Substring(int1, 1);
            result.Add(new GrifMessage(MessageType.Internal, valueChar));
        }
    }

    private static void Exec_GetLayer(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        // Gets a value in a specific grod layer. p[0]=layer, p[1]=key
        CheckParameterCount(p, 2);
        if (string.IsNullOrEmpty(p[0].Value))
        {
            throw new SystemException($"{GETLAYER_TOKEN}...): Layer name cannot be blank");
        }
        var layerGrod = grod.GetGrod(p[0].Value);
        if (layerGrod == null)
        {
            result.Add(new GrifMessage(MessageType.Internal, ""));
            return;
        }
        var value = layerGrod.Get(p[1].Value, false);
        result.Add(new GrifMessage(MessageType.Internal, value));
    }

    private static void Exec_GetInChannel(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        var value = grod.Get(INCHANNEL, true);
        result.Add(new GrifMessage(MessageType.Internal, value));
        grod.Remove(INCHANNEL, false); // Clear after reading
    }

    private static void Exec_GetList(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{GETLIST_TOKEN}): List name cannot be blank");
        }
        var long1 = GetNumberValue(p[1].Value);
        var value = GetListItem(grod, script, p[0].Value, long1);
        result.Add(new GrifMessage(MessageType.Internal, value));
    }

    private static void Exec_GetMap(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{GETMAP_TOKEN}): Map name cannot be blank");
        }
        var key = p[0].Value;
        var height = grod.GetNumber($"{key}{MAP_HEIGHT_SUFFIX}", true);
        var width = grod.GetNumber($"{key}{MAP_WIDTH_SUFFIX}", true);
        if (height == 0 || width == 0)
        {
            throw new SystemException($"{GETMAP_TOKEN}): Map not defined: {key}");
        }
        var map = new MapObj
        {
            Key = key,
            Height = height,
            Width = width,
            Map = new long[height, width]
        };
        for (int y = 0; y < height; y++)
        {
            var rowKey = $"{key}{MAP_ROW_MIDFIX}{y}";
            var row = grod.Get(rowKey, true);
            var items = row.Split(',');
            if (items.Length != width)
            {
                throw new SystemException($"{GETMAP_TOKEN}): Map row has wrong number of items: {key}.{y} Width = {width}, Count = {items.Length}");
            }
            for (int x = 0; x < width; x++)
            {
                map.Map[y, x] = long.Parse(items[x]);
            }
        }
        result.Add(new GrifMessage(MessageType.Data, "MapObj", map));
    }

    private static void Exec_GetMapItem(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 3);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{GETMAPITEM_TOKEN}): Map name cannot be blank");
        }
        var key = p[0].Value;
        var y = GetNumberValue(p[1].Value);
        var x = GetNumberValue(p[2].Value);
        var height = grod.GetNumber($"{key}{MAP_HEIGHT_SUFFIX}", true);
        var width = grod.GetNumber($"{key}{MAP_WIDTH_SUFFIX}", true);
        if (height == 0 || width == 0)
        {
            throw new SystemException($"{GETMAPITEM_TOKEN}): Map not defined: {key}");
        }
        if (y < 0 || y >= height || x < 0 || x >= width)
        {
            throw new SystemException($"{GETMAPITEM_TOKEN}): Index out of range: {y},{x} for {height},{width}");
        }
        var rowKey = $"{key}{MAP_ROW_MIDFIX}{y}";
        var value = GetNumberValue(GetListItem(grod, script, rowKey, x));
        result.Add(new GrifMessage(MessageType.Internal, value.ToString()));
    }

    private static void Exec_GetValue(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var value = GetValue(grod, GetGlobalOrLocal(grod, script, p[0].Value, true));
        result.Add(new GrifMessage(MessageType.Internal, value));
    }

    private static void Exec_GoLabel(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        for (int i = 0; i < script.Tokens.Length - 1; i++)
        {
            if (script.Tokens[i] == LABEL_TOKEN
                && script.Tokens[i + 1] == p[0].Value
                && script.Tokens[i + 2] == ")")
            {
                script.Index = i;
                script.GoLabelFlag = true;
            }
        }
    }

    private static void Exec_GreaterThan(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var isNull0 = IsNull(p[0].Value);
        var isNull1 = IsNull(p[1].Value);
        if (!isNull0 && isNull1)
        {
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
        else if (isNull0)
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
        else if (long.TryParse(p[0].Value, out long long1) && long.TryParse(p[1].Value, out long long2))
        {
            result.Add(new GrifMessage(MessageType.Internal, TrueFalse(long1 > long2)));
        }
        else
        {
            result.Add(new GrifMessage(MessageType.Internal,
                TrueFalse(string.Compare(p[0].Value, p[1].Value, OIC) > 0)));
        }
    }

    private static void Exec_GreaterThanOrEquals(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var isNull0 = IsNull(p[0].Value);
        var isNull1 = IsNull(p[1].Value);
        if (isNull1)
        {
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
        else if (isNull0)
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
        else if (long.TryParse(p[0].Value, out long long1) && long.TryParse(p[1].Value, out long long2))
        {
            result.Add(new GrifMessage(MessageType.Internal, TrueFalse(long1 >= long2)));
        }
        else
        {
            result.Add(new GrifMessage(MessageType.Internal,
                TrueFalse(string.Compare(p[0].Value, p[1].Value, OIC) >= 0)));
        }
    }

    private static void Exec_If(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        result.AddRange(ProcessIf(grod, script));
    }

    private static void Exec_IndexOf(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        if (IsNull(p[0].Value) || IsNull(p[1].Value))
        {
            throw new SystemException("IndexOf parameters cannot be empty");
        }
        var index = p[0].Value.IndexOf(p[1].Value, OIC);
        result.Add(new GrifMessage(MessageType.Internal, index.ToString()));
    }

    private static void Exec_InsertAtList(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 3);
        var long1 = GetNumberValue(p[1].Value);
        InsertAtListItem(grod, script, p[0].Value, long1, p[2].Value);
    }

    private static void Exec_IsBool(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        try
        {
            var boolAnswer = IsTrue(p[0].Value);
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
        catch (Exception)
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
    }

    private static void Exec_IsFalse(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var boolAnswer = IsTrue(p[0].Value);
        result.Add(new GrifMessage(MessageType.Internal, TrueFalse(!boolAnswer)));
    }

    private static void Exec_IsNull(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        result.Add(new GrifMessage(MessageType.Internal, TrueFalse(IsNull(p[0].Value))));
    }

    private static void Exec_IsNumber(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        if (long.TryParse(p[0].Value, out _))
        {
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
        else
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
    }

    private static void Exec_IsScript(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var value = GetGlobalOrLocal(grod, script, p[0].Value, true);
        if (IsNull(value))
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
        else
        {
            result.Add(new GrifMessage(MessageType.Internal, TrueFalse(IsScript(value))));
        }
    }

    private static void Exec_IsTrue(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var boolAnswer = IsTrue(p[0].Value);
        result.Add(new GrifMessage(MessageType.Internal, TrueFalse(boolAnswer)));
    }

    private static void Exec_Label(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        script.GoLabelFlag = false;
    }

    private static void Exec_Len(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        result.Add(new GrifMessage(MessageType.Internal, p[0].Value.Length.ToString()));
    }

    private static void Exec_LessThan(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var isNull0 = IsNull(p[0].Value);
        var isNull1 = IsNull(p[1].Value);
        if (isNull0 && !isNull1)
        {
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
        else if (isNull1)
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
        else if (long.TryParse(p[0].Value, out long long1) && long.TryParse(p[1].Value, out long long2))
        {
            result.Add(new GrifMessage(MessageType.Internal, TrueFalse(long1 < long2)));
        }
        else
        {
            result.Add(new GrifMessage(MessageType.Internal,
                TrueFalse(string.Compare(p[0].Value, p[1].Value, OIC) < 0)));
        }
    }

    private static void Exec_LessThanOrEquals(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var isNull0 = IsNull(p[0].Value);
        var isNull1 = IsNull(p[1].Value);
        if (isNull0)
        {
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
        else if (isNull1)
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
        else if (long.TryParse(p[0].Value, out long long1) && long.TryParse(p[1].Value, out long long2))
        {
            result.Add(new GrifMessage(MessageType.Internal, TrueFalse(long1 <= long2)));
        }
        else
        {
            result.Add(new GrifMessage(MessageType.Internal,
                TrueFalse(string.Compare(p[0].Value, p[1].Value, OIC) <= 0)));
        }
    }

    private static void Exec_ListContains(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var answer = InList(grod, script, p[0].Value, p[1].Value);
        result.Add(new GrifMessage(MessageType.Internal, TrueFalse(answer)));
    }

    private static void Exec_ListContainsAll(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var list2 = SplitList(grod.Get(p[1].Value, true));
        foreach (var item2 in list2)
        {
            if (!InList(grod, script, p[0].Value, item2))
            {
                result.Add(new GrifMessage(MessageType.Internal, FALSE));
                return;
            }
        }
        result.Add(new GrifMessage(MessageType.Internal, TRUE));
    }

    private static void Exec_ListLength(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{LISTLENGTH_TOKEN}): List name cannot be blank");
        }
        var value = GetGlobalOrLocal(grod, script, p[0].Value, true);
        if (IsNull(value))
        {
            result.Add(new GrifMessage(MessageType.Internal, "0"));
        }
        else
        {
            var list1 = SplitList(value);
            result.Add(new GrifMessage(MessageType.Internal, list1.Length.ToString()));
        }
    }

    private static void Exec_Lower(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        result.Add(new GrifMessage(MessageType.Internal, p[0].Value.ToLower()));
    }

    private static void Exec_Max(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterAtLeastOne(p);
        var answer = long.MinValue;
        foreach (var param in p)
        {
            var long1 = GetNumberValue(param.Value);
            answer = Math.Max(answer, long1);
        }
        result.Add(new GrifMessage(MessageType.Internal, answer.ToString()));
    }

    private static void Exec_Min(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterAtLeastOne(p);
        var answer = long.MaxValue;
        foreach (var param in p)
        {
            var long1 = GetNumberValue(param.Value);
            answer = Math.Min(answer, long1);
        }
        result.Add(new GrifMessage(MessageType.Internal, answer.ToString()));
    }

    private static void Exec_Mod(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        long1 %= long2;
        result.Add(new GrifMessage(MessageType.Internal, long1.ToString()));
    }

    private static void Exec_ModTo(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(GetGlobalOrLocal(grod, script, p[0].Value, true));
        var long2 = GetNumberValue(p[1].Value);
        long1 %= long2;
        SetGlobalOrLocal(grod, script, p[0].Value, long1.ToString());
    }

    private static void Exec_Msg(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var tempResult = Process(grod, GetGlobalOrLocal(grod, script, p[0].Value, true));
        foreach (var msgItem in tempResult)
        {
            if (msgItem.Type == MessageType.Text || msgItem.Type == MessageType.Internal)
            {
                var value = msgItem.Value;
                if (!string.IsNullOrEmpty(value)) // whitespace is allowed
                {
                    result.Add(new GrifMessage(MessageType.Text, value));
                }
            }
        }
        result.Add(new GrifMessage(MessageType.Text, NL_CHAR));
    }

    private static void Exec_Mul(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        long1 *= long2;
        result.Add(new GrifMessage(MessageType.Internal, long1.ToString()));
    }

    private static void Exec_MulTo(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(GetGlobalOrLocal(grod, script, p[0].Value, true));
        var long2 = GetNumberValue(p[1].Value);
        long1 *= long2;
        SetGlobalOrLocal(grod, script, p[0].Value, long1.ToString());
    }

    private static void Exec_Neg(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var long1 = GetNumberValue(p[0].Value);
        long1 = -long1;
        result.Add(new GrifMessage(MessageType.Internal, long1.ToString()));
    }

    private static void Exec_NegTo(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var long1 = GetNumberValue(GetGlobalOrLocal(grod, script, p[0].Value, true));
        long1 = -long1;
        SetGlobalOrLocal(grod, script, p[0].Value, long1.ToString());
    }

    private static void Exec_Newline(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        result.Add(new GrifMessage(MessageType.Text, NL_CHAR));
    }

    private static void Exec_NotEqual(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var isNull0 = IsNull(p[0].Value);
        var isNull1 = IsNull(p[1].Value);
        if (isNull0 && isNull1)
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
        else if (isNull0 || isNull1)
        {
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
        else if (string.Compare(p[0].Value, p[1].Value, OIC) == 0)
        {
            result.Add(new GrifMessage(MessageType.Internal, FALSE));
        }
        else if (long.TryParse(p[0].Value, out long long1) && long.TryParse(p[1].Value, out long long2))
        {
            result.Add(new GrifMessage(MessageType.Internal, TrueFalse(long1 != long2)));
        }
        else
        {
            result.Add(new GrifMessage(MessageType.Internal, TRUE));
        }
    }

    private static void Exec_NotFunction(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        try
        {
            var boolAnswer = IsTrue(p[0].Value);
            result.Add(new GrifMessage(MessageType.Internal, TrueFalse(!boolAnswer)));
        }
        catch (Exception)
        {
            result.Add(new GrifMessage(MessageType.Internal, NULL));
        }
    }

    private static void Exec_OnGoLabel(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterAtLeastOne(p);
        var int1 = (int)GetNumberValue(p[0].Value);
        if (int1 > 0 && int1 < p.Count) // else fall through
        {
            var value = p[int1].Value;
            for (int i = 0; i < script.Tokens.Length - 1; i++)
            {
                if (script.Tokens[i] == LABEL_TOKEN
                    && script.Tokens[i + 1] == value
                    && script.Tokens[i + 2] == ")")
                {
                    script.Index = i;
                    script.GoLabelFlag = true;
                }
            }
        }
    }

    private static void Exec_Rand(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var long1 = GetNumberValue(p[0].Value);
        if (long1 < 0 || long1 > 100)
        {
            throw new SystemException($"{RAND_TOKEN}{p[0].Value}): Value must be 0 to 100");
        }
        var long2 = _random.Next(100);
        var boolAnswer = long2 < long1;
        result.Add(new GrifMessage(MessageType.Internal, TrueFalse(boolAnswer)));
    }

    private static void Exec_RemoveAtList(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[1].Value);
        RemoveAtListItem(grod, script, p[0].Value, long1);
    }

    private static void Exec_Replace(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParmeterCountBetween(p, 3, 4);
        if (p.Count == 3)
        {
            result.Add(new GrifMessage(MessageType.Internal, p[0].Value.Replace(p[1].Value, p[2].Value, OIC)));
            return;
        }
        // replace p[3] times
        var long1 = GetNumberValue(p[3].Value);
        var value = p[0].Value;
        var start = 0;
        while (long1 > 0)
        {
            var index = value.IndexOf(p[1].Value, start, OIC);
            if (index < 0)
                break;
            value = value[..index] + p[2].Value + value[(index + p[1].Value.Length)..];
            start = index + p[2].Value.Length;
            long1--;
        }
        result.Add(new GrifMessage(MessageType.Internal, value));
    }

    private static void Exec_Return(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        script.Index = script.Tokens.Length;
        script.ReturnFlag = true; // End processing
    }

    private static void Exec_ReturnValue(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        result.Add(new GrifMessage(MessageType.Internal, p[0].Value));
        script.Index = script.Tokens.Length;
        script.ReturnFlag = true; // End processing
    }

    private static void Exec_Rnd(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var long1 = GetNumberValue(p[0].Value);
        if (long1 < 0 || long1 > int.MaxValue)
        {
            throw new SystemException($"{RND_TOKEN}{p[0].Value}): Value must be 0 to {int.MaxValue}.");
        }
        var int1 = _random.Next((int)long1);
        result.Add(new GrifMessage(MessageType.Internal, int1.ToString()));
    }

    private static void Exec_Script(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var value = GetGlobalOrLocal(grod, script, p[0].Value, true);
        if (!string.IsNullOrWhiteSpace(value))
        {
            if (!IsScript(value))
            {
                result.Add(new GrifMessage(MessageType.Text, value));
            }
            else
            {
                var newScript = CreateScript(value, p[0].Value);
                ProcessScript(grod, newScript, result);
            }
        }
    }

    private static void Exec_Set(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        SetGlobalOrLocal(grod, script, p[0].Value, p[1].Value);
    }

    private static void Exec_SetArray(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 4);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{SETARRAY_TOKEN}): Array name cannot be blank");
        }
        var long1 = GetNumberValue(p[1].Value); // y
        var long2 = GetNumberValue(p[2].Value); // x
        SetArrayItem(grod, script, p[0].Value, long1, long2, p[3].Value);
    }

    private static void Exec_SetBit(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        if (long1 < 0 || long2 < 0 || long2 > 30)
        {
            throw new SystemException($"{SETBIT_TOKEN}{long1},{long2}): Invalid parameters");
        }
        var longAnswer = long1 | (long)Math.Pow(2, long2);
        result.Add(new GrifMessage(MessageType.Internal, longAnswer.ToString()));
    }

    private static void Exec_SetChar(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 3);
        var int1 = (int)GetNumberValue(p[1].Value);
        if (int1 < 0)
        {
            throw new SystemException($"{SETCHAR_TOKEN}): Index out of range");
        }
        if (IsNull(p[2].Value))
        {
            throw new SystemException($"{SETCHAR_TOKEN}): Character not supplied");
        }
        if (p[2].Value.Length > 1)
        {
            throw new SystemException($"{SETCHAR_TOKEN}): Replacement is too long");
        }
        var value = p[0].Value;
        if (int1 == value.Length)
        {
            value += p[2].Value[0];
        }
        else if (int1 > value.Length)
        {
            value += new string(' ', int1 - value.Length - 1) + p[2].Value[0];
        }
        else
        {
            value = value[..int1] + p[2].Value[0] + value[(int1 + 1)..];
        }
        result.Add(new GrifMessage(MessageType.Internal, value));
    }

    private static void Exec_SetLayer(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        // Set a value in a specific grod layer. p[0]=layer, p[1]=key, p[2]=value
        CheckParameterCount(p, 3);
        if (string.IsNullOrEmpty(p[0].Value))
        {
            throw new SystemException($"{SETLAYER_TOKEN}...): Layer name cannot be blank");
        }
        var layerGrod = grod.GetGrod(p[0].Value);
        if (layerGrod == null)
        {
            layerGrod = new Grod()
            {
                Name = p[0].Value,
                Parent = grod.Parent
            };
            grod.Parent = layerGrod;
        }
        layerGrod.Set(p[1].Value, p[2].Value);
    }

    private static void Exec_SetList(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 3);
        var long1 = GetNumberValue(p[1].Value);
        SetListItem(grod, script, p[0].Value, long1, p[2].Value);
    }

    private static void Exec_SetMap(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{SETMAP_TOKEN}): Map name cannot be blank");
        }
        var key = p[0].Value;
        if (script.ExtraValue == null)
        {
            throw new SystemException($"{SETMAP_TOKEN}{key}): Map data not supplied");
        }
        var map = (MapObj)script.ExtraValue;
        var height = grod.GetNumber($"{key}{MAP_HEIGHT_SUFFIX}", true);
        var width = grod.GetNumber($"{key}{MAP_WIDTH_SUFFIX}", true);
        if (height == 0 && width == 0)
        {
            height = map.Height;
            width = map.Width;
            grod.Set($"{key}{MAP_HEIGHT_SUFFIX}", map.Height);
            grod.Set($"{key}{MAP_WIDTH_SUFFIX}", map.Width);
        }
        else if (height != map.Height || width != map.Width)
        {
            throw new SystemException($"{SETMAP_TOKEN}{key}): Map height and width don't match defined");
        }
        var line = new StringBuilder();
        for (int y = 0; y < height; y++)
        {
            line.Clear();
            for (int x = 0; x < width; x++)
            {
                if (x > 0) line.Append(',');
                line.Append(map.Map[y, x]);
            }
            var rowKey = $"{key}{MAP_ROW_MIDFIX}{y}";
            grod.Set(rowKey, line.ToString());
        }
    }

    private static void Exec_SetMapItem(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 4);
        if (string.IsNullOrWhiteSpace(p[0].Value))
        {
            throw new SystemException($"{SETMAPITEM_TOKEN}): Map name cannot be blank");
        }
        var key = p[0].Value;
        var y = GetNumberValue(p[1].Value);
        var x = GetNumberValue(p[2].Value);
        var height = grod.GetNumber($"{key}{MAP_HEIGHT_SUFFIX}", true);
        var width = grod.GetNumber($"{key}{MAP_WIDTH_SUFFIX}", true);
        if (height == 0 || width == 0)
        {
            throw new SystemException($"{SETMAPITEM_TOKEN}): Map not defined: {key}");
        }
        if (y < 0 || y >= height || x < 0 || x >= width)
        {
            throw new SystemException($"{SETMAPITEM_TOKEN}): Index out of range: {y},{x} for {height},{width}");
        }
        var rowKey = $"{key}{MAP_ROW_MIDFIX}{y}";
        var value = GetNumberValue(p[3].Value);
        SetListItem(grod, script, rowKey, x, value.ToString());
    }

    private static void Exec_SetOutChannel(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        if (p.Count == 1)
        {
            result.Add(new GrifMessage(MessageType.OutChannel, p[0].Value));
        }
        else if (p.Count == 2)
        {
            result.Add(new GrifMessage(MessageType.OutChannel, p[0].Value, p[1].Value));
        }
    }

    private static void Exec_Sub(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(p[0].Value);
        var long2 = GetNumberValue(p[1].Value);
        long1 -= long2;
        result.Add(new GrifMessage(MessageType.Internal, long1.ToString()));
    }

    private static void Exec_Substring(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParmeterCountBetween(p, 2, 3);
        var long1 = GetNumberValue(p[1].Value);
        long long2;
        if (p.Count == 2)
        {
            long2 = p[0].Value.Length - long1;
        }
        else
        {
            long2 = GetNumberValue(p[2].Value);
        }
        if (long1 < 0 || long2 < 0 || long1 + long2 > p[0].Value.Length)
        {
            throw new SystemException($"{SUBSTRING_TOKEN}{p[0].Value},{long1},{long2}): Invalid parameters");
        }
        result.Add(new GrifMessage(MessageType.Internal, p[0].Value.Substring((int)long1, (int)long2)));
    }

    private static void Exec_SubTo(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var long1 = GetNumberValue(GetGlobalOrLocal(grod, script, p[0].Value, true));
        var long2 = GetNumberValue(p[1].Value);
        long1 -= long2;
        SetGlobalOrLocal(grod, script, p[0].Value, long1.ToString());
    }

    private static void Exec_Swap(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 2);
        var value1 = GetGlobalOrLocal(grod, script, p[0].Value, true);
        var value2 = GetGlobalOrLocal(grod, script, p[1].Value, true);
        SetGlobalOrLocal(grod, script, p[0].Value, value2);
        SetGlobalOrLocal(grod, script, p[1].Value, value1);
    }

    private static void Exec_ToBinary(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var long1 = GetNumberValue(p[0].Value);
        result.Add(new GrifMessage(MessageType.Internal, Convert.ToString(long1, 2)));
    }

    private static void Exec_ToHex(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        var long1 = GetNumberValue(p[0].Value);
        result.Add(new GrifMessage(MessageType.Internal, long1.ToString("X")));
    }

    private static void Exec_Trim(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        result.Add(new GrifMessage(MessageType.Internal, p[0].Value.Trim()));
    }

    private static void Exec_Upper(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        CheckParameterCount(p, 1);
        result.Add(new GrifMessage(MessageType.Internal, p[0].Value.ToUpper()));
    }

    private static void Exec_While(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        result.AddRange(ProcessWhile(grod, script));
    }

    private static void Exec_Write(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        // don't need to check parameter count
        foreach (var item in p) // concatenate all parameters
        {
            result.Add(new GrifMessage(MessageType.Text, item.Value, item.ExtraValue));
        }
    }

    private static void Exec_WriteLine(Grod grod, ScriptObj script, List<GrifMessage> p, List<GrifMessage> result)
    {
        // don't need to check parameter count
        foreach (var item in p) // concatenate all parameters
        {
            result.Add(new GrifMessage(MessageType.Text, item.Value, item.ExtraValue));
        }
        result.Add(new GrifMessage(MessageType.Text, NL_CHAR));
    }

    private static void Exec_UserDefinedNoParams(Grod grod, ScriptObj script, string token, List<GrifMessage> result)
    {
        // user-defined script name without parameters
        var value = GetGlobalOrLocal(grod, script, token, true);
        if (IsNull(value))
        {
            throw new SystemException($"{token}: User-defined function is null");
        }
        var newScript = CreateScript(value, token);
        ProcessScript(grod, newScript, result);
    }

    private static void Exec_UserDefined(Grod grod, ScriptObj script, string token, List<GrifMessage> p, List<GrifMessage> result)
    {
        var keys = grod.Keys(token, true, true);
        if (keys.Count == 0)
        {
            throw new SystemException($"{token}): User-defined function not found");
        }
        if (keys.Count > 1)
        {
            throw new SystemException($"{token}): Multiple definitions found for user-defined function");
        }
        var key = keys[0];
        if (!key.EndsWith(')'))
        {
            throw new SystemException($"{key}: Invalid key format");
        }
        var placeholders = key[(key.IndexOf('(') + 1)..^1].Split(',');
        if (placeholders.Length < p.Count)
        {
            throw new SystemException($"{token}): Too many parameters specified");
        }
        // allow optional parameters in definition. set them all to NULL ("").
        while (placeholders.Length > p.Count)
        {
            p.Add(new GrifMessage(MessageType.Internal, NULL));
        }
        var value = GetGlobalOrLocal(grod, script, key, true);
        if (IsNull(value))
        {
            throw new SystemException($"{key}: User-defined function is null");
        }
        // change placeholders "$x" to "@get(_x)" and set the value of "_x" at start
        for (int i = placeholders.Length - 1; i >= 0; i--)
        {
            var placeholder = placeholders[i].Trim();
            var paramValue = p[i].Value;
            if (paramValue == "") paramValue = NULL;
            value = $"{SET_TOKEN}_{placeholder},{paramValue}) " + value;
        }
        var userScript = CreateScript(value, key);
        ProcessScript(grod, userScript, result);
    }
}
