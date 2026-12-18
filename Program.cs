using System.Globalization;
using System.Numerics;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

var app = builder.Build();

app.MapGet("/", () => Results.Text("OK", "text/plain"));
app.MapGet("/songinpavel2006_gmail_com", HandleLcm);

app.Run();

static IResult HandleLcm(HttpRequest request)
{
    var xValues = request.Query["x"];
    var yValues = request.Query["y"];

    if (xValues.Count != 1 || yValues.Count != 1 ||
        !TryParseNatural(xValues[0], out var x) ||
        !TryParseNatural(yValues[0], out var y))
    {
        return Results.Text("NaN", "text/plain");
    }

    var gcd = BigInteger.GreatestCommonDivisor(x, y);
    var lcm = (x / gcd) * y;

    return Results.Text(lcm.ToString(CultureInfo.InvariantCulture), "text/plain");
}

static bool TryParseNatural(string? input, out BigInteger value)
{
    value = BigInteger.Zero;

    if (string.IsNullOrEmpty(input))
    {
        return false;
    }

    foreach (var c in input)
    {
        if (c < '0' || c > '9')
        {
            return false;
        }
    }

    return BigInteger.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out value)
        && value > BigInteger.Zero;
}
