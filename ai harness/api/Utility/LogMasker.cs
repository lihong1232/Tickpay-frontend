using System.Text.Json.Nodes;

namespace Utility
{
    // 日志中的敏感字段脱敏
    public class LogMasker
    {
        private static readonly string[] SensitiveKeys = { "password", "pwd", "token", "secret" };
        private const string MaskValue = "***";

        public static string MaskJson(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return json;
            }
            try
            {
                JsonNode? node = JsonNode.Parse(json);
                MaskNode(node);
                return node == null ? json : node.ToJsonString();
            }
            catch (Exception)
            {
                // 无法解析时不记录原文，避免泄露
                return MaskValue;
            }
        }

        private static void MaskNode(JsonNode? node)
        {
            JsonObject? obj = node as JsonObject;
            if (obj != null)
            {
                foreach (string key in obj.Select(item => item.Key).ToList())
                {
                    if (IsSensitive(key))
                    {
                        obj[key] = MaskValue;
                    }
                    else
                    {
                        MaskNode(obj[key]);
                    }
                }
                return;
            }

            JsonArray? array = node as JsonArray;
            if (array != null)
            {
                foreach (JsonNode? item in array)
                {
                    MaskNode(item);
                }
            }
        }

        private static bool IsSensitive(string key)
        {
            foreach (string sensitive in SensitiveKeys)
            {
                if (key.IndexOf(sensitive, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
