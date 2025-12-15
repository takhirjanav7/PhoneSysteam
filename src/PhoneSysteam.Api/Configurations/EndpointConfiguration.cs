using PhoneSysteam.Api.Endpoints;

namespace PhoneSysteam.Api.Configurations;

public static class EndpointConfiguration
{
    public static void ConfigureEndpoints(this WebApplication app)
    {
        // Auth
        app.MapAuthEndpoints();

        // Users
        app.MapUserEndpoints();

        // Phones
        app.MapPhoneEndpoints();
    }
}
