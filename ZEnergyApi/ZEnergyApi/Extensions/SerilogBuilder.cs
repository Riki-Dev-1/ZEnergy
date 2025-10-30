using Serilog;

namespace ZEnergyApi.Extensions
{
    public static class SerilogBuilder
    {
        public static WebApplicationBuilder UseSerilog(this WebApplicationBuilder builder)
        {
            builder.Host.UseSerilog((hostingContext, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(hostingContext.Configuration)
                    .Enrich.FromLogContext();
            });

            return builder;
        }
    }    
}
