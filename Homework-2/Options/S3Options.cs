namespace DzAWS.Options;

public class S3Options
{
    public required string Region { get; set; }
    public required string Bucket { get; set; }
    public string? AccessKey { get; set; }
    public string? SecretKey { get; set; }
}