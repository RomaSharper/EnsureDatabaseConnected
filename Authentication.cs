namespace EnsureDatabaseConnected;

public class Authentication(string value)
{
    public string Value { get; } = value;

    public override string ToString() => Value;

    public static List<Authentication> Authentications { get; } =
    [
        new Authentication("User & Password"),
        new Authentication("Windows credentials")
    ];
}