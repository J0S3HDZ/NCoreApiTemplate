using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using System.Configuration;
using System.IO;
using System.Linq;
using WebApplication1.Database;

namespace WebApplication1
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Latest); // Add MVC services
            services.AddScoped<Data_ODP>(); // Register Data_ODP for dependency injection
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My Api", Version = "v1" }); // Define Swagger document
                c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First()); // Resolve conflicts by taking the first description
            });
        }


        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {

            // Serve default static files from wwwroot (IIS)
            app.UseStaticFiles();

            // Serve custom static files for Swagger UI
           /* app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(env.ContentRootPath, "swagger-ui")),
                RequestPath = "/swagger-ui"
            });*/

            // Serve other static files from "WebSite" directory
            /*app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(env.ContentRootPath, "WebSite")),
                RequestPath = "/website"
            });*/


            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint($"v1/swagger.json", "My API V1"); // URL to the Swagger JSON
                //c.InjectStylesheet($"../swagger-ui/custom.css"); // Custom CSS
                c.DocumentTitle = "MyApi | Swagger Title"; // Custom document title
                //c.InjectJavascript($"../swagger-ui/custom-script.js"); // Custom JS
            });

            app.UseMvc(); // Use MVC routing
        }
    }
}