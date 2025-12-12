using StudentManagement;
using StudentManagement.Modals.Students;
using StudentManagement.Services.Common;
using StudentManagement.Services.Student;
using System.Reflection.Metadata.Ecma335;

namespace StudentManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            string BaseUrl = builder.Configuration["Api:BaseUrl"];

            builder.Services.AddScoped(http => new HttpClient
            {
                BaseAddress = new Uri(BaseUrl)
            });

            builder.Services.AddScoped<IStudent, StudentService>();
            builder.Services.AddScoped<ToastrService>();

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
