using System.Text.Json;
using System.Text.Json.Serialization;

namespace Vortex.Common.Results;

public class ResultJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        if (!typeToConvert.IsGenericType)
            return false;

        return typeToConvert.GetGenericTypeDefinition() == typeof(Result<>);
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        Type valueType = typeToConvert.GetGenericArguments()[0];
        Type converterType = typeof(ResultJsonConverter<>).MakeGenericType(valueType);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }
}

public class ResultJsonConverter<T> : JsonConverter<Result<T>>
{
    public override Result<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        bool isSuccess = false;
        if (root.TryGetProperty("isSuccess", out var isSuccessProp) || root.TryGetProperty("IsSuccess", out isSuccessProp))
        {
            isSuccess = isSuccessProp.GetBoolean();
        }

        string error = string.Empty;
        if (root.TryGetProperty("error", out var errorProp) || root.TryGetProperty("Error", out errorProp))
        {
            error = errorProp.GetString() ?? string.Empty;
        }

        string? errorCode = null;
        if (root.TryGetProperty("errorCode", out var errorCodeProp) || root.TryGetProperty("ErrorCode", out errorCodeProp))
        {
            errorCode = errorCodeProp.GetString();
        }

        if (isSuccess)
        {
            T? value = default;
            if (root.TryGetProperty("value", out var valueProp) || root.TryGetProperty("Value", out valueProp))
            {
                value = JsonSerializer.Deserialize<T>(valueProp.GetRawText(), options);
            }
            return Result<T>.Success(value!);
        }

        return Result<T>.Failure(string.IsNullOrEmpty(error) ? "Error" : error, errorCode);
    }

    public override void Write(Utf8JsonWriter writer, Result<T> value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteBoolean("isSuccess", value.IsSuccess);
        writer.WriteBoolean("isFailure", value.IsFailure);
        writer.WriteString("error", value.Error);
        writer.WriteString("errorCode", value.ErrorCode);

        if (value.IsSuccess)
        {
            writer.WritePropertyName("value");
            JsonSerializer.Serialize(writer, value.Value, options);
        }
        else
        {
            writer.WriteNull("value");
        }

        writer.WriteEndObject();
    }
}
