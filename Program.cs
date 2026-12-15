using System.Numerics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/lesha_mak34_gmail_com", (string x, string y) =>
{
    if (BigInteger.TryParse(x, out BigInteger a) && BigInteger.TryParse(y, out BigInteger b))
    {
        return GetLowestCommonMultiple(a, b).ToString();
    }
    else
    {
        return "NaN";
    }
})
.WithName("LowestCommonMultiple");

app.Run();

BigInteger GetLowestCommonMultiple(BigInteger a, BigInteger b)
{
    return a * b / GCD(a, b);
}

BigInteger GCD(BigInteger a, BigInteger b)
{
    if (b > a) return GCD(b, a);

    if (b == 0) return a;

    return GCD(b, a % b);
}
// 4 2
// 2 0
// 24 10
// 10 4
// 4 2
// 2 0
