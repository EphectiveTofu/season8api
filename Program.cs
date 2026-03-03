using Microsoft.EntityFrameworkCore;
using season8api.Services.Context;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<season8api.Services.BlogItemService>();
builder.Services.AddScoped<season8api.Services.UserService>();
builder.Services.AddScoped<season8api.Services.PasswordService>();

var connectionString = builder.Configuration.GetConnectionString("myBlogString2");
builder.Services.AddDbContext<DataContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
