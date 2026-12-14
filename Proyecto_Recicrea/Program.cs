using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Proyecto_Recicrea.Data;
using Proyecto_Recicrea.Models;
using Proyecto_Recicrea.Services;

var cultura = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.GetCultureInfo("es-EC").Clone();
cultura.NumberFormat.NumberDecimalSeparator = ".";
cultura.NumberFormat.NumberGroupSeparator = ",";
System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultura;
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = cultura;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o =>
{
    o.ModelMetadataDetailsProviders.Add(new MensajesValidacion());
    var msj = o.ModelBindingMessageProvider;
    msj.SetValueMustNotBeNullAccessor(_ => "Obligatorio");
    msj.SetMissingBindRequiredValueAccessor(_ => "Obligatorio");
    msj.SetAttemptedValueIsInvalidAccessor((v, _) => $"El valor '{v}' no es válido");
    msj.SetValueMustBeANumberAccessor(_ => "Debe ser un número");
    msj.SetValueIsInvalidAccessor(v => $"El valor '{v}' no es válido");
    msj.SetUnknownValueIsInvalidAccessor(_ => "Valor no válido");
});
builder.Services.AddDbContext<RecicreaContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Recicrea")));
builder.Services.AddScoped<CorreoService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Cuenta/Login";
        o.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
        o.Cookie.Name = "Recicrea.Sesion";
        o.Cookie.HttpOnly = true;
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        // Si el ADM bloquea/inactiva la cuenta o cambia su rol, la sesión abierta deja de valer.
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var db = ctx.HttpContext.RequestServices.GetRequiredService<RecicreaContext>();
            var id = int.Parse(ctx.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var u = await db.Usuarios.AsNoTracking().Include(x => x.Rol).FirstOrDefaultAsync(x => x.Id == id);
            if (u == null || u.Estado != EstadoCuenta.Activo || u.Rol.Codigo != ctx.Principal.FindFirstValue(ClaimTypes.Role))
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddAntiforgery(o => o.Cookie.Name = "Recicrea.Formularios");
builder.Services.Configure<Microsoft.AspNetCore.Mvc.CookieTempDataProviderOptions>(o => o.Cookie.Name = "Recicrea.Mensajes");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RecicreaContext>();
    db.Database.Migrate();
    RecicreaContext.SembrarAdmin(db, app.Configuration);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
