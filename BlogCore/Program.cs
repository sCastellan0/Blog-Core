using BlogCoreSolution.AccesoDatos.Datos;
using BlogCoreSolution.AccesoDatos.Datos.Repository;
using BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository;
using BlogCoreSolution.AccesoDatos.Inicializador;
using BlogCoreSolution.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("ConexionSQL") ?? throw new InvalidOperationException("Connection string 'ConexionSQL' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<AplicationUser,IdentityRole>(options => 
options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultUI();
builder.Services.AddControllersWithViews();

//Agregar el contenedor de trabajo al contenedor IoC de inyeccion de dependencias
//¿Que es el IoC?, este objetos, resuelve incidencias automaticamente y controla el ciclo de vida de los objetos

builder.Services.AddScoped<IContenedorTrabajo, ContenedorTrabajo>();
//El AddScoped definen cuanto tiempo vive el objeto
//(se crea una instacia por peticion http y se reutilizan durante toda la peticion y finalmente se destruye)

//siembra de datos
builder.Services.AddScoped<IInicializadorBD, InicializadorBD>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

//Metodo que ejecuta la simbra de datos
SiembraDatos();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{area=Cliente}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();

//Funcionalidad metodo siembra de datos
void SiembraDatos()
{
    using (var scope = app.Services.CreateScope())
    {
        var inicializadorDB = scope.ServiceProvider.GetRequiredService<IInicializadorBD>();
        inicializadorDB.Inicializar();
        
    }
}
