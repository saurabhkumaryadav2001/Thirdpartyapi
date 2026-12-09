namespace ThirdPartyApiDemo.Configuration;

public sealed class JsonPlaceholderOptions
{
    public const string SectionName = "JsonPlaceholder";

    public string BaseUrl { get; set; } = "https://jsonplaceholder.typicode.com/";
    public int TimeoutSeconds { get; set; } = 10;
}
