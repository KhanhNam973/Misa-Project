using Misa.Api.Middleware;
using Misa.Core.Interface.Repository;
using Misa.Core.Interface.Service;
using Misa.Core.Service;
using Misa_Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
// ------------------------------------

builder.Services.AddScoped<IShiftRepo, ShiftRepo>();
builder.Services.AddScoped<IShiftService, ShiftService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowVueApp");
// ------------------------------------

app.UseMiddleware<ValidateExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();