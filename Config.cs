namespace ConfigManager;

public class Config
{
    private bool isLineRecivedFromUser = false;
    private string _filePath = "";
    private static bool isKeyCorrect(string key) =>
        !key.All(ch => char.IsLetterOrDigit(ch) || " -_".Contains(ch));
    public static ConfigLine createConfigLine(string key, 
        ConfigDataType type = ConfigDataType._string, 
        object? defaultValue = null,
        string? comment = null, 
        bool isRequired = false, 
        bool canFill = false
    ){
        if(isKeyCorrect(key))
            throw new ArgumentException($"Ключ {key} содержит недопустимые символы. Допустимы только буквы, цифры, пробел, дефис и нижнее подчеркивание.");

        return new()
        {
            key = key,
            type = type,
            defaultValue = defaultValue,
            comment = comment,
            isRequired = isRequired,
            canFill = canFill
        };
    }
    private List<ConfigLine> configLines = new List<ConfigLine>();
    public Config(string filePath = "config.config", List<ConfigLine>? initialConfigLines = null)
    {
        configLines = initialConfigLines ?? new();
        _filePath = filePath;

        checkFilePath(filePath);
            
        importConfigLines(
            getConfigLines(filePath)
        );
    }
    private void checkFilePath(string filePath)
    {
        if(!File.Exists(filePath))
            noConfigFile(filePath);
    }
    private string getUncorrectTypeMessage(ConfigLine? line) =>
        $"Не корректный тип данных ({line?.type.ToString().TrimStart('_')})";
    private bool isLineNull(ConfigLine? line) =>
        line == null || line.value == null;
    private ConfigLine? getLine(string key) => 
        configLines.FirstOrDefault(l => l.key == key);
    private bool isLineTypeCorrect<T>(ConfigLine? line, ConfigDataType expectedType, out T? val)
    {
        val = default;
        if (line == null || line.type != expectedType)
            return false;
        if (line.value is T t)
        {
            val = t;
            return true;
        }
        return false;
    }
    
    public T? get<T>(string key)
    {
        Type t = typeof(T);

        if (t == typeof(int))    return (T)(object)getInteger(key);
        if (t == typeof(long))   return (T)(object)getLong(key);
        if (t == typeof(string)) return (T)(object)getString(key);
        if (t == typeof(float))  return (T)(object)getFloat(key);
        if (t == typeof(bool))   return (T)(object)getBoolean(key);

        throw new TypeAccessException($"Тип данных не поддерживается");
    }
    private T? getValue<T>(string key, ConfigDataType expectedType) where T : struct
    {
        ConfigLine? line = getLine(key);
        
        if (isLineNull(line))
            return null;
        if (isLineTypeCorrect<T>(line, expectedType, out T value))
            return value;
        
        throw new TypeAccessException(getUncorrectTypeMessage(line));
    }
    public string? getString(string key)
    {
        ConfigLine? line = getLine(key);
        if (isLineNull(line)) return null;
        if (isLineTypeCorrect<string>(line, ConfigDataType._string, out string? value))
            return value;

        throw new TypeAccessException(getUncorrectTypeMessage(line));
    }
    public int? getInteger(string key) => getValue<int>(key, ConfigDataType._integer);
    public long? getLong(string key) => getValue<long>(key, ConfigDataType._long);
    public bool? getBoolean(string key) => getValue<bool>(key, ConfigDataType._bool);
    public float? getFloat(string key) => getValue<float>(key, ConfigDataType._float);
    
    private string[] getConfigLines(string filePath)
    {
        return File.ReadAllLines(filePath)
            .Select(line => line.Split('#')[0].Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToArray();
    }
    private void noConfigFile(string filePath)
    {
        File.Create(filePath).Close();
        File.WriteAllText(filePath, getExtractedValues());
        throw new FileNotFoundException($"Конфиг не был найден по пути: {filePath} Пожалуйста, заполните конфиг и перезапустите программу.");
    }
    private bool isLineNeedToBeRecivedFromUser(ConfigLine? line) =>
        line?.canFill == true && line.value == null && line?.defaultValue == null;
    private bool isLineNeedToBeDefault(ConfigLine? line) => 
        line?.value == null && line?.defaultValue != null;
    private bool isLineRequered(ConfigLine? line) => 
        line?.isRequired == true && line?.value == null;
    private void importConfigLines(string[] _configLines)
    {
        Dictionary<string, string> configDictionary = getStringValues(_configLines);

        foreach (ConfigLine? line in configLines)
        {
            if (configDictionary.TryGetValue(line?.key ?? "no_key", out string? value))
                line?.value = getObjectValue(line);

            if(isLineNeedToBeRecivedFromUser(line)){
                string userInput = getValueFromUser(line);

                if(!string.IsNullOrEmpty(userInput))
                    line?.value = getObjectValue(line);
            }
            else if (isLineNeedToBeDefault(line))
                line?.value = line.defaultValue;

            if(isLineRequered(line))
                throw new FileLoadException($"Конфиг не был заполнен по ключу {line?.key} или тип данных не соответствует (нужен {getTypeName(line?.type)}). Пожалуйста, заполните конфиг и перезапустите программу.");
        }
        
        saveInFile();
    }
    private string getValueFromUser(ConfigLine? line)
    {
        isLineRecivedFromUser = true;

        Console.Write($"Введите значение для ключа {line?.key} ({line?.type.ToString().TrimStart('_')}): ");
        return Console.ReadLine() ?? "";
    }
    private void saveInFile()
    {
        if (isLineRecivedFromUser)
            File.WriteAllText(_filePath, getExtractedValues());
    }
    private static string getTypeName(ConfigDataType? type)
    {
        return type?.ToString().TrimStart('_') ?? "string";
    }
    private object? getObjectValue(ConfigLine line)
    {
        if(line.type == ConfigDataType._integer && line.value is int intValue)
            return intValue;
        else if(line.type == ConfigDataType._string && !string.IsNullOrEmpty(line?.value?.ToString()))
            return line.value.ToString();
        else if(line?.type == ConfigDataType._float && line.value is float floatValue)
            return floatValue;
        else if(line?.type == ConfigDataType._bool && line.value is bool boolValue)
            return boolValue;
        else if(line?.type == ConfigDataType._long && line.value is long longValue)
            return longValue;
        else
            return null;
    }
    private Dictionary<string, string> getStringValues(string[] _configLines)
    {
        return _configLines
            .Select(line => line.Split(new[] { '=' }, 2))
            .Where(parts => parts.Length >= 2)
            .Select(parts => new { 
                Key = parts[0].Trim().TrimStart('*'), 
                Value = parts[1].Trim() 
            })
            .GroupBy(x => x.Key)
            .ToDictionary(
                g => g.Key, 
                g => g.Last().Value 
            );
    }
    private string getExtractedValues() =>
        string.Join("\n", configLines.Select(line => 
            $"{(line.isRequired ? "*" : "")}{line.key}={line.value ?? line.defaultValue}{(line.comment == null ? "" : $" #{line.comment}")}"
        ));
}