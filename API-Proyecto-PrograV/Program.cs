using API_Proyecto_PrograV.Services;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Mantiene los nombres de propiedades tal como en los Models (IdEmpleado, etc.)
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (ajusta orígenes si tienes front aparte)
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("Default", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ==== DI: registra todos tus servicios ADO.NET ====
builder.Services.AddScoped<EmpleadoService>();
builder.Services.AddScoped<DepartamentoService>();
builder.Services.AddScoped<RolService>();
builder.Services.AddScoped<VacacionService>();
builder.Services.AddScoped<PeticionService>();
builder.Services.AddScoped<UsuarioService>();


// ==== Si implementas JWT, habilita Authentication aquí ====
// builder.Services.AddAuthentication(/* tu esquema */);
// builder.Services.AddAuthorization();

var app = builder.Build();

// Manejo global de errores (respuesta amigable)
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        var problem = new
        {
            title = "Ocurrió un error inesperado.",
            status = 500,
            traceId = context.TraceIdentifier
        };
        await context.Response.WriteAsJsonAsync(problem);
    });
});

// Swagger solo en Development (ajusta si quieres en Prod)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Default");

// ==== Si habilitas JWT ====
// app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
