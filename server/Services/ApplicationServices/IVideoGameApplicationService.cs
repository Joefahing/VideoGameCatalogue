using Server.DTOs;
using Server.Entities;

namespace Server.Services;

public interface IVideoGameApplicationService
{
	Task DeleteVideoGame(int id);
	Task<List<VideoGameDto>> GetAllVideoGame();
	Task<EditVideoGameDto> GetEditVideoGame(int id);
	Task UpdateVideoGame(int id, VideoGameDto videoGameDto);
}