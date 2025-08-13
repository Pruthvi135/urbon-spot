using Microsoft.EntityFrameworkCore;
using SmartParking.API.Data;
using SmartParking.API.Services;

namespace SmartParking.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure Services
            builder.Services.AddDbContext<ParkingContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReactApp",
                    policy => policy.WithOrigins("http://localhost:3000", "https://localhost:3000")
                                    .AllowAnyHeader()
                                    .AllowAnyMethod());
            });

            // No Authentication or Authorization services added here!

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Register application services
            builder.Services.AddTransient<EmailService>();
            builder.Services.AddTransient<ParkingSpotService>();
            builder.Services.AddTransient<BookingService>();
            builder.Services.AddTransient<PaymentService>();
            builder.Services.AddTransient<ParkingStructureService>();
            builder.Services.AddScoped<OwnerService>();

            // Build application
            var app = builder.Build();

            // Configure middleware
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowReactApp");

            app.UseHttpsRedirection();

            // Do not use authentication or authorization middleware
            // app.UseAuthentication();
            // app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
