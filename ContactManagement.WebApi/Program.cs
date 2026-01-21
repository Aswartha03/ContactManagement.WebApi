using ContactManagement.Infrastructure.Data;
using ContactManagement.Infrastructure.Mappings;
using ContactManagement.Infrastructure.Repositories;
using ContactManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace ContactManagement.WebApi
{
    public class Program
    { 
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer(); 
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))) ;
            builder.Services.AddScoped<IContactRepository , ContactRepository>();
            builder.Services.AddScoped<IContactService , ContactService>();
            builder.Services.AddAutoMapper(typeof(ContactProfile).Assembly);
			var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.MapFallback(() => Results.NotFound(new
            {
                Message = "Endpoint is not found",
                status = 404 
			}));
            app.Run();
        }
    }
}
