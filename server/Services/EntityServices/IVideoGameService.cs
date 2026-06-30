using Server.Entities;

namespace Server.Services;

public interface IVideoGameService
{
	Task<VideoGame?> GetVideoGameById(int id);
	Task<List<VideoGame>> GetAllVideoGames();
	Task DeleteVideoGame(VideoGame videoGame);
	Task UpdateVideoGame(VideoGame currentVideoGame, VideoGame updatedVideoGame);
}