using OnionVb02.WebApi.MappingProfiles;

namespace OnionVb02.WebApi.MapperResolvers
{
    public static class VmMapperResolver
    {
        public static void AddVmMapperService(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(VmMappingProfile));
        }
    }
}
