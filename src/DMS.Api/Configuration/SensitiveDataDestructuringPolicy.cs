using System.Diagnostics.CodeAnalysis;
using Serilog.Core;
using Serilog.Events;

namespace DMS.Api.Configuration;

public sealed class SensitiveDataDestructuringPolicy : IDestructuringPolicy
{
    private static readonly HashSet<string> SensitivePropertyNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Password",
        "SenderEmailPassword",
        "ConnectionString"
    };

    public bool TryDestructure(object value, ILogEventPropertyValueFactory propertyValueFactory, [MaybeNullWhen(false)] out LogEventPropertyValue result)
    {
        result = null;

        var type = value.GetType();
        if (type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal))
        {
            return false;
        }

        var properties = new List<LogEventProperty>();
        foreach (var property in type.GetProperties().Where(p => p.CanRead))
        {
            var propertyName = property.Name;
            var propertyValue = property.GetValue(value);
            var scalarValue = propertyValue as string;

            if (SensitivePropertyNames.Contains(propertyName) || LooksLikeConnectionStringWithPassword(scalarValue))
            {
                properties.Add(new LogEventProperty(propertyName, new ScalarValue("[REDACTED]")));
            }
            else
            {
                properties.Add(new LogEventProperty(propertyName, propertyValueFactory.CreatePropertyValue(propertyValue, true)));
            }
        }

        result = new StructureValue(properties, type.Name);
        return true;
    }

    private static bool LooksLikeConnectionStringWithPassword(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return value.Contains("Password=", StringComparison.OrdinalIgnoreCase)
            || value.Contains("Pwd=", StringComparison.OrdinalIgnoreCase);
    }
}
