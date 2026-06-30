using Microsoft.EntityFrameworkCore;
using Server.Database;
using Server.Entities;

namespace Server.Services;

public class PlatformService(VideoGameDbContext context) : IPlatformService
{
    private readonly VideoGameDbContext _context = context;

	public async Task<List<Platform>> GetAllPlatforms()
    {
        return await _context.Platforms.ToListAsync();
    }
}
