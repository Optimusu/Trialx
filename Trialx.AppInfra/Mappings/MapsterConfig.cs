using Mapster;
using Trialx.Domain.Entities;

namespace Trialx.AppInfra.Mappings;

public static class MapsterConfig
{
    public static void RegisterMappings()
    {
        var config = TypeAdapterConfig.GlobalSettings;

        config.NewConfig<Manager, Manager>()
             .Ignore(dest => dest.Corporation!);
    }
}