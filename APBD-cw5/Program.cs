using System.Text.Json;
using System.Text.Json.Serialization;
using APBD_cw5.Data;
using APBD_cw5.Services;

namespace APBD_cw5;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();

        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
            });

        builder.Services.AddScoped<IRoomService, RoomsService>();
        builder.Services.AddScoped<IReservationService, ReservationService>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        else
        {
            app.UseHttpsRedirection();
        }

        app.MapControllers();

        InMemoryDatabase.EnsureSeeded();

        app.Run();
    }
}
