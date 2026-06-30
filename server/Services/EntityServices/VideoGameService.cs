using Microsoft.EntityFrameworkCore;
using Server.Database;
using Server.Entities;
using Server.Services;

public class VideoGameService(VideoGameDbContext context) : IVideoGameService
{
	private readonly VideoGameDbContext _context = context;

	public async Task DeleteVideoGame(VideoGame videoGame)
	{
		_context.VideoGames.Remove(videoGame);
		await _context.SaveChangesAsync();
	}

	public Task<List<VideoGame>> GetAllVideoGames()
	{
		return _context.VideoGames
			.Include(v => v.Platform)
			.Include(v => v.Genres)
			.ToListAsync();
	}

	public Task<VideoGame?> GetVideoGameById(int id)
	{
		return _context.VideoGames
			.Include(v => v.Platform)
			.Include(v => v.Genres)
			.FirstOrDefaultAsync(v => v.Id.Equals(id));
	}

	public async Task UpdateVideoGame(VideoGame currentVideoGame, VideoGame updatedVideoGame)
	{
		currentVideoGame.Name = updatedVideoGame.Name;
		currentVideoGame.Description = updatedVideoGame.Description;
		currentVideoGame.Picture = updatedVideoGame.Picture;
		currentVideoGame.Price = updatedVideoGame.Price;
		currentVideoGame.PlatformId = updatedVideoGame.PlatformId;
		currentVideoGame.LastModifiedDate = DateTime.UtcNow;

		HashSet<int> genreIds = [..updatedVideoGame.Genres.Select(g => g.Id)];

		currentVideoGame.Genres = await _context.Genres
			.Where(g => genreIds.Contains(g.Id))
			.ToListAsync();

		await _context.SaveChangesAsync();
	}
}