using MealWebApi.Service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient<MealService>();
builder.Services.AddCors(
    options =>
    {
        options.AddPolicy("AllowAngular",
            policy =>
            {
                policy
                    .WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
    });


// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAngular");
app.UseAuthorization();




app.MapControllers();

app.Run();