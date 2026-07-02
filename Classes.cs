public enum ConfigDataType
{
    _string,
    _integer,
    _float,
    _bool,
    _long,
}
public class ConfigLine
{
    public string? key;
    public ConfigDataType type = ConfigDataType._string;
    public object? value;
    public object? defaultValue;
    public string? comment;
    public bool isRequired = false;
    public bool canFill = false;
}