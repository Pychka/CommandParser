using AdditionalHelpers;

namespace TestClient;

public class Parameter<T> : IParameter
{
    public string Name { get; set; } = null!;

    public T Value { get; set; } = default!;

    public bool IsRequired { get; set; }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T1">T1 type must be like type of T</typeparam>
    /// <returns></returns>
    public T1? GetValue<T1>()
    {
        if (Value is T1 t)
            return t;
        return default;
    }
    /// <summary>
    /// Method for show info about parameter for user
    /// </summary>
    /// <returns>A summary of parameter</returns>
    public string Print() =>
        $"{Name}:{typeof(T).Name}-{IsRequired}";


    /// <summary>
    /// Can set value for parameter
    /// </summary>
    /// <param name="value"></param>
    /// <returns>Result of set value for parameter</returns>
    /// <exception cref="ApplicationException">If format is incorrect like json</exception>
    public bool TrySetValue(string value)
    {
        try
        {
            if (JsonService.Deserialize<T>(value) is T obj)
            {
                Value = obj;
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            throw new ApplicationException(ex.Message);
        }
    }
}
