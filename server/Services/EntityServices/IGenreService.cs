using Server.Entities;

namespace Server.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllGenres();
}
