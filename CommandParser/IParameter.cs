namespace TestClient;

public interface IParameter
{
    public string Name { get; set; }

    public bool IsRequired { get; set; }

    public string Print();

    public bool TrySetValue(string value);
    public T? GetValue<T>();
}
