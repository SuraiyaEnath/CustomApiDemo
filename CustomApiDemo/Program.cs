using CustomApiDemo.Filters;
using CustomApiDemo.Middleware;


var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddControllers(options =>
{
    
    options.Filters.Add(new AddCustomHeaderActionFilter());
    
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.TypeFilterAttribute(typeof(CustomExceptionFilter)));
});

builder.Services.AddScoped<CustomExceptionFilter>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRequestLogging(); 

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
