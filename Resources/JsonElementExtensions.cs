using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace YouPander.Resources
{
    public static class JsonElementExtensions
    {
        public static string? GetStringOrNull(this JsonElement el, string property)
        {
            if (el.ValueKind == JsonValueKind.Object &&
                el.TryGetProperty(property, out JsonElement value) &&
                value.ValueKind == JsonValueKind.String)
            {
                string? text = value.GetString();

                return string.IsNullOrWhiteSpace(text) ? null : text;
            }

            return null;
        }
    }
}
