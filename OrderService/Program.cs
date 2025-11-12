using OrderService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register the typed ProductApiClient and configure base address to ProductService
builder.Services.AddHttpClient<ProductApiClient>(client =>
{
    // Change this to the ProductService base URL
    client.BaseAddress = new Uri("https://localhost:7219");
    // optional: set default request headers or timeouts
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
