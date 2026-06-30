using Server.Entities;

namespace Server.Services;

public interface IPlatformService
{
    Task<List<Platform>> GetAllPlatforms();
}
