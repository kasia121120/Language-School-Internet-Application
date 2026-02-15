using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;

namespace Pollyglot.Intranet
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews(options =>
            {
                var provider = options.ModelBindingMessageProvider;
                provider.SetValueIsInvalidAccessor(_ => "To pole jest obowiązkowe.");
                provider.SetValueMustNotBeNullAccessor(_ => "To pole jest obowiązkowe.");
                provider.SetAttemptedValueIsInvalidAccessor((_, __) => "To pole jest obowiązkowe.");
                provider.SetMissingBindRequiredValueAccessor(_ => "To pole jest obowiązkowe.");
                provider.SetMissingKeyOrValueAccessor(() => "To pole jest obowiązkowe.");
            });

            builder.Services.AddDbContext<PollyglotContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Dashboard}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
