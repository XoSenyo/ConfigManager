Ссылка на dll https://raw.githubusercontent.com/XoSenyo/ConfigManager/refs/heads/main/bin/Debug/net10.0/ConfigManager.dll


базовый код для тестов 
```
using ConfigManager;

Config config = new Config("config.config", new List<ConfigLine>
{
    Config.createConfigLine("string_Key", ConfigDataType._string, isRequired: true, comment: "This is a string key"),
    Config.createConfigLine("integer_Key", ConfigDataType._integer, isRequired: false, comment: "This is an integer key"),
    Config.createConfigLine("float_Key", ConfigDataType._float, isRequired: true, comment: "This is a float key"),
    Config.createConfigLine("long_Key", ConfigDataType._long, isRequired: false, comment: "This is a long key", canFill: true),
    Config.createConfigLine("bool_Key", ConfigDataType._bool, isRequired: true, canFill: true),
});

Console.WriteLine($"string_Key: {config.getString("string_Key")}");
Console.WriteLine($"integer_Key: {config.getInteger("integer_Key")}");
Console.WriteLine($"float_Key: {config.getFloat("float_Key")}");
Console.WriteLine($"long_Key: {config.getLong("long_Key")}");
Console.WriteLine($"bool_Key: {config.getBoolean("bool_Key")}");

Console.WriteLine($"nonexistent_Key: {config.get<string>("its_key")}");


```
