var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllersWithViews();

// 🔐 Autenticação (IMPORTANTE)
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Entrar/Index";
        options.AccessDeniedPath = "/Entrar/AcessoNegado";
    });

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔐 ORDEM IMPORTA
app.UseAuthentication(); // 👈 TEM QUE TER
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();