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
    if (int.TryParse(x, out int a) && int.TryParse(y, out int b))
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

int GetLowestCommonMultiple(int a, int b)
{
    return a * b / GCD(a, b);
}

int GCD(int a, int b)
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
