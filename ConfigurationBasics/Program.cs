using ConfigurationBasics.Models;

var builder = WebApplication.CreateBuilder(args);


//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddOptions<MySettingsOption>().Bind(builder.Configuration.GetSection("MySettings"));
builder.Configuration.AddJsonFile("MySetings.json", optional: true, reloadOnChange: true);

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.MapGet("/", () => "Hello World!");


app.Run();
