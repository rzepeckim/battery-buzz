using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace BatteryBuzz.Core.Readers;

/// <summary>
/// Minimal parser for XML property lists, as printed by <c>ioreg -a</c>.
/// Produces <see cref="Dictionary{TKey,TValue}"/> for dicts, <see cref="List{T}"/> for arrays,
/// and string, long, double or bool for scalars. Dates and data blobs stay as strings.
/// </summary>
public static class PlistParser
{
    public static object? Parse(string xml)
    {
        // The plist header references an external DTD. Ignore it so nothing is ever fetched.
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Ignore,
            XmlResolver = null,
        };

        using var stringReader = new StringReader(xml);
        using var reader = XmlReader.Create(stringReader, settings);
        var document = XDocument.Load(reader);

        var root = document.Root;
        if (root is null || root.Name.LocalName != "plist")
        {
            return null;
        }

        var first = root.Elements().FirstOrDefault();
        return first is null ? null : ParseNode(first);
    }

    private static object? ParseNode(XElement element)
    {
        switch (element.Name.LocalName)
        {
            case "dict":
                return ParseDict(element);
            case "array":
                return element.Elements().Select(ParseNode).ToList();
            case "string":
            case "date":
            case "data":
                return element.Value;
            case "integer":
                return long.TryParse(element.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i)
                    ? i
                    : null;
            case "real":
                return double.TryParse(element.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var d)
                    ? d
                    : null;
            case "true":
                return true;
            case "false":
                return false;
            default:
                return null;
        }
    }

    private static Dictionary<string, object?> ParseDict(XElement dict)
    {
        var result = new Dictionary<string, object?>(StringComparer.Ordinal);
        string? pendingKey = null;

        foreach (var child in dict.Elements())
        {
            if (child.Name.LocalName == "key")
            {
                pendingKey = child.Value;
            }
            else if (pendingKey is not null)
            {
                result[pendingKey] = ParseNode(child);
                pendingKey = null;
            }
        }

        return result;
    }
}
