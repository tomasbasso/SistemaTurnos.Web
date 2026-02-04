var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10MB
});

builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient("TurnosApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7021/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddScoped<SistemaTurnos.Web.Services.ITurnoService, SistemaTurnos.Web.Services.TurnoService>();
builder.Services.AddScoped<SistemaTurnos.Web.Services.IProfesionalService, SistemaTurnos.Web.Services.ProfesionalService>();
builder.Services.AddScoped<SistemaTurnos.Web.Services.IAuthService, SistemaTurnos.Web.Services.AuthService>();
builder.Services.AddScoped<SistemaTurnos.Web.Services.IHorarioService, SistemaTurnos.Web.Services.HorarioService>();
builder.Services.AddScoped<SistemaTurnos.Web.Services.IServicioService, SistemaTurnos.Web.Services.ServicioService>();
builder.Services.AddScoped<SistemaTurnos.Web.Services.IBloqueoTiempoService, SistemaTurnos.Web.Services.BloqueoTiempoService>();
builder.Services.AddScoped<SistemaTurnos.Web.Services.IHistorialService, SistemaTurnos.Web.Services.HistorialService>();
builder.Services.AddScoped<SistemaTurnos.Web.Services.IPersonaService, SistemaTurnos.Web.Services.PersonaService>();
builder.Services.AddScoped<SistemaTurnos.Web.Services.IUsuarioService, SistemaTurnos.Web.Services.UsuarioService>();
builder.Services.AddScoped<SistemaTurnos.Web.Services.IAdminService, SistemaTurnos.Web.Services.AdminService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
