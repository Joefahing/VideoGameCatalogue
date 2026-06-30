using Microsoft.EntityFrameworkCore;
using Server.Database;
using Server.Entities;

namespace Server.Services;

public class GenreService(VideoGameDbContext context) : IGenreService
{
    private readonly VideoGameDbContext _context = context;

	public async Task<List<Genre>> GetAllGenres()
    {
        return await _context.Genres.ToListAsync();
    }
}
