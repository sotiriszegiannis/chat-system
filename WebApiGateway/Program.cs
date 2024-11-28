using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Abstractions;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.Resource;
using Serilog;
using Tcp;

namespace WebApiGateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Host.UseSerilog((context, configuration) =>
                                configuration.ReadFrom.Configuration(context.Configuration));
            builder.Services.AddScoped<Client>();
            builder.Services.AddSingleton(x => new ServerConfiguration(builder.Configuration["SpeechServer:Ip"], int.Parse(builder.Configuration["SpeechServer:Port"]!)));

            var app = builder.Build();
            app.UseSwagger();
            app.UseSwaggerUI();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseCors(policy =>
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod());
            }
            else
            {
                app.UseCors(policy =>
                        policy.SetIsOriginAllowed(origin =>
                        {
                            // Allow http and https for localhost, and only https for the production domain
                            return (origin.StartsWith("http://localhost") || 
                                    origin.StartsWith("https://localhost")) ||
                                    origin == "https://your-production-domain.com";
                        })
                        .AllowAnyHeader()
                        .AllowAnyMethod());

            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            Console.WriteLine("Starting server");
            app.Run();
        }
    }
}
