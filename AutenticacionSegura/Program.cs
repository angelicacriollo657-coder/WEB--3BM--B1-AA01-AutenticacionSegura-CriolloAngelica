//identity
using Autenticacion3capasBM.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;

var builder = WebApplication.CreateBuilder(args);

//.
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(
builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<ApplicationDbContext>();

//Activa el sistema completo de usuarios y roles
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    //Define las reglas mínimas de seguridad de la contraseña
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.SignIn.RequireConfirmedAccount = false;

    //bloqueo temporal por intentos fallidos
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.Lockout.AllowedForNewUsers = true;
})
//.AddRoles<IdentityRole>()
//Le dice a Identity que guarde usuarios, roles y datos de seguridad en las tablas de SQL
.AddEntityFrameworkStores<ApplicationDbContext>()
//Registra los proveedores de tokens para confirmación de correo y restablecimiento de contraseña
.AddDefaultTokenProviders();

//cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});


// Add services to the container.
builder.Services.AddControllersWithViews();

//.
builder.Services.AddRazorPages();

//.Email sender
builder.Services.AddTransient<IEmailSender, EmailSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

//quién es?: revisa el pase de entrada (la cookie) del usuario
app.UseAuthentication();
//¿puede pasar aqui?: revisa el rol y decide permisos
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

//para los roles y usuarios iniciales
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Administrador", "Cliente" };

    foreach (var rol in roles)
    {
        if (!await roleManager.RoleExistsAsync(rol))
        {
            await roleManager.CreateAsync(
                new IdentityRole(rol));
        }
    }

    //para crear un administrador inicial
    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    string correoAdmin = "admin@correo.com";

    var admin = await userManager.FindByEmailAsync(correoAdmin);

    if (admin == null)
    {
        admin = new ApplicationUser
        {
            UserName = correoAdmin,
            Email = correoAdmin,
            EmailConfirmed = true
        };

        await userManager.CreateAsync(admin, "Admin123*");

        await userManager.AddToRoleAsync(
            admin,
            "Administrador");
    }
}

app.Run();
