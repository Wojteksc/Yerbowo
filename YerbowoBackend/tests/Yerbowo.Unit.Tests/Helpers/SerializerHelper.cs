namespace Yerbowo.Unit.Tests.Helpers;

public static class SerializerHelper
{
    public static byte[] SerializeObjectToBytes(object testObject)
        => Encoding.UTF8.GetBytes(System.Text.Json.JsonSerializer.Serialize(testObject));

    public static T? DeserializeObjectFromBytes<T>(byte[] bytes)
        => System.Text.Json.JsonSerializer.Deserialize<T>(bytes);
}
