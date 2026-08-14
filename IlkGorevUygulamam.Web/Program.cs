using IlkGorevUygulamam.Web.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("IlkGorevUygulamamPostgreSQL");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Veritabanı bağlantısı bulunamadı. " +
        "ConnectionStrings:IlkGorevUygulamamPostgreSQL anahtarını User Secrets içine ekleyin.");
}

NpgsqlConnectionStringBuilder connectionSettings;

try
{
    connectionSettings = new NpgsqlConnectionStringBuilder(connectionString);
}
catch (ArgumentException)
{
    throw new InvalidOperationException(
        "Veritabanı bağlantı ayarı okunamadı. User Secrets içindeki bağlantı bilgisini kontrol edin.");
}

var allowedLocalHosts = new[] { "localhost", "127.0.0.1" };

if (!allowedLocalHosts.Contains(connectionSettings.Host, StringComparer.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "Bu eğitim uygulaması yalnızca yerel PostgreSQL sunucusuna bağlanabilir. " +
        "Host değeri localhost veya 127.0.0.1 olmalıdır.");
}

if (string.IsNullOrWhiteSpace(connectionSettings.Database) ||
    !connectionSettings.Database.EndsWith("_dev", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "Bu eğitim uygulaması yalnızca geliştirme veritabanını kullanır. " +
        "Veritabanı adı _dev ile bitmelidir.");
}

if (!string.Equals(
        connectionSettings.Username,
        "ilkgorevuygulamam_app",
        StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "User Secrets içindeki PostgreSQL rolü ilkgorevuygulamam_app olmalıdır.");
}

builder.Services.AddDbContext<IlkGorevUygulamamDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<IlkGorevUygulamamDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
