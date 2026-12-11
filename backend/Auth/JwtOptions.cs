namespace backend.Auth;

public class JwtOptions
{
    public string Issuer { get; set; } = "TatenergoKipAuthServer";
    public string Audience { get; set; } = "TatenergoKipClient";
    public string SigningKey { get; set; } = "SuperSecretKeyForTatenergoKip2026SystemMinimum64BytesLongRequiredByJwtAlgorithm123456";
    public int ExpirationMinutes { get; set; } = 120;
}
