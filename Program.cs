using Microsoft.EntityFrameworkCore;
using ProductCatalog.Data;
using ProductCatalog.Middleware;
using ProductCatalog.Repositories;
using ProductCatalog.Services;

var builder = WebApplication.CreateBuilder(args);

// Контроллеры; атрибут [ApiController] автоматически возвращает 400 при ошибках валидации
builder.Services.AddControllers();

// Swagger: генерация OpenAPI-документа и UI (для .NET 8 — через пакет Swashbuckle)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ProductCatalog API",
        Version = "v1",
        Description = "RESTful API для управления товарами и категориями товаров"
    }));

// Подключение EF Core к SQLite (строка подключения — в appsettings.json)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Регистрация репозиториев и сервисов через DI
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// При запуске создаём базу данных и наполняем её демо-данными, если она пуста.
// Для учебного проекта этого достаточно; в продакшене вместо EnsureCreated
// применяют миграции: db.Database.Migrate().
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

// Swagger UI доступен по адресу /swagger (сам документ — /swagger/v1/swagger.json)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Централизованная обработка ошибок (404, 409, 500 в формате ProblemDetails)
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

app.Run();

