namespace TestClient;

public class BooleanParameter : IParameter
{
    public string Name { get; set; } = null!;
    public bool IsRequired { get => field; set => field = false; }
    public bool IsOn { get; set; }
    public string Print()
    {
        return $"{Name}:boolean-false";
    }
    public bool TrySetValue(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            IsOn = true;
            return true;
        }
        return false;
    }
    public T1? GetValue<T1>()
    {
        if (IsOn is T1 t)
            return t;
        return default;
    }
}
