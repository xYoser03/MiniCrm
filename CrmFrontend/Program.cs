using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using CrmFrontend;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Componente principal donde se renderiza la App
builder.RootComponents.Add<App>("#app");

// Metaetiquetas adicionales
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configuración del HttpClient para conectarse a la API Backend
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5005/") });

// Registro de los servicios del cliente para inyección de dependencias
builder.Services.AddScoped<CrmFrontend.Services.EmpresaService>();
builder.Services.AddScoped<CrmFrontend.Services.ContactoService>();
builder.Services.AddScoped<CrmFrontend.Services.ActividadService>();

await builder.Build().RunAsync();
