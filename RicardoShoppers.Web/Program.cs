using Blazored.LocalStorage;
using Ricardo.Models;
using Ricardo.Plugins.Services;
using Ricardo.Plugins.Services.Interfaces;
using RicardoShoppers.Web.Components;
using RicardoShoppers.Web.Infrastructure;

namespace RicardoShoppers.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Create New Products

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();

            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddBlazoredLocalStorage();

            builder.Services.AddSingleton<Basket>(option => { return new Basket(); });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
