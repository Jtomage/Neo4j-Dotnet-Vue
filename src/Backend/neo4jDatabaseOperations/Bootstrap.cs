using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Neo4j.Driver;

namespace Neo4jDataLayer
{
  public static class Bootstrap
  {
    public static IServiceCollection AddNeo4jDataLayer(this IServiceCollection services, Action<Neo4jConfig> neo4jAction)
    {
      // register configuration
      services.Configure(neo4jAction);

      // register IDriver
      services.AddSingleton<IDriver>(x =>
      {
        var options = x.GetRequiredService<IOptions<Neo4jConfig>>();

        // validate options
        options.Value.Validate();

        var driver = GraphDatabase.Driver
        (
          options.Value.Uri,
          AuthTokens.Basic(options.Value.User, options.Value.Password)
        );

        // Optional: Connectivity check to fail-fast on startup
        driver.VerifyConnectivityAsync().GetAwaiter().GetResult();

        return driver;
      });

      return services;
    }
  }
}
