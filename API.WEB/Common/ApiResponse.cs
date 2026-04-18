using System.Text.Json.Serialization;

namespace API.WEB.Common;

public class ApiResponse<T>
{
    public bool Status { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Value { get; set; }

    public string Msg { get; set; } = string.Empty;

    public static ApiResponse<T> Ok(T value, string msg = "")
    {
        return new ApiResponse<T>
        {
            Status = true,
            Value = value,
            Msg = msg
        };
    }

    public static ApiResponse<T> Error(string msg)
    {
        return new ApiResponse<T>
        {
            Status = false,
            Value = default,
            Msg = msg
        };
    }
}

public class ApiResponse
{
    public bool Status { get; set; }
    public string Msg { get; set; } = string.Empty;

    public static ApiResponse Ok(string msg = "")
    {
        return new ApiResponse { Status = true, Msg = msg };
    }

    public static ApiResponse Error(string msg)
    {
        return new ApiResponse { Status = false, Msg = msg };
    }
}
