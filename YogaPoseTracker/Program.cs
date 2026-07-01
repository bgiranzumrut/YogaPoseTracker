using Microsoft.EntityFrameworkCore;
using YogaPoseTracker.Data;
// Section 1 
// Created BUILDER object that will configure everything
// before the app starts.
var builder = WebApplication.CreateBuilder(args);

// Section 2
// Add services to the container.
// Dependency Injection is used to add services to the container. 

// Register your controller.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// let Swagger know about the API endpoints and generate documentation for them.
builder.Services.AddEndpointsApiExplorer();

// Register the Swagger generator, which will generate the Swagger document for your API.
builder.Services.AddSwaggerGen();

// AddDbContext method is used to register the YogaTrackerContext class, used SQLite db and yoga.db file
builder.Services.AddDbContext<YogaTrackerContext>(options => 
    options.UseSqlite("Data Source=yoga.db"));

// Section 3
// Builder collected all the services and configurations, now we build the app.
var app = builder.Build();

// Section 4
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Section 5
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Starts listening for incoming HTTP requests and routes them to the appropriate controllers based on the configured endpoints.
app.Run();
