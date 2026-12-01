namespace WHQCore.Libraries.SpecialRules;

public class RuleParameters
{
    private readonly Dictionary<string, object> _values = new();

    public IReadOnlyDictionary<string, object> Values => _values;

    public RuleParameters Add(string key, object value)
    {
        _values[key] = value;
        return this;
    }

    public T? Get<T>(string key)
    {
        if (_values.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }

        return default;
    }

    public bool Has(string key)
    {
        return _values.ContainsKey(key);
    }

    public RuleParameters AddIfNotNull(string key, object? value)
    {
        if (value is not null)
        {
            _values[key] = value;
        }

        return this;
    }
}