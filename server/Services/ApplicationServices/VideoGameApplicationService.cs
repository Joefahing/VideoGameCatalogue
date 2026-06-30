using Server.DTOs;
using Server.Entities;
using Server.Exceptions;

namespace Server.Services;

public class VideoGameApplicationService(IVideoGameService videoGameService, IPlatformService platformService, IGenreService genreService) : IVideoGameApplicationService
{
	private readonly IVideoGameService _videoGameService = videoGameService;
	private readonly IPlatformService _platformService = platformService;
	private readonly IGenreService _genreService = genreService;

	public async Task DeleteVideoGame(int id)
	{
		VideoGame? videoGame = await _videoGameService.GetVideoGameById(id);

		if (videoGame == null) throw new ItemNotFoundException($"Video Game {id} not found.");

		await _videoGameService.DeleteVideoGame(videoGame);
	}

	public async Task<List<VideoGameDto>> GetAllVideoGame()
	{
		List<VideoGame> videoGames = await _videoGameService.GetAllVideoGames();
		List<VideoGameDto> videoGameDtos = [..videoGames.Select(v => VideoGameDto.Map(v))];

		return videoGameDtos;
	}

	public async Task<EditVideoGameDto> GetEditVideoGame(int id)
	{
		VideoGame? videoGame = await _videoGameService.GetVideoGameById(id);

		if (videoGame == null) throw new ItemNotFoundException($"Video Game {id} not found.");

		List<Platform> platforms = await _platformService.GetAllPlatforms();
		List<Genre> genres = await _genreService.GetAllGenres();

		VideoGameDto videoGameDto = VideoGameDto.Map(videoGame);
		List<PlatformDto> platformDtos = [..platforms.Select(p => PlatformDto.Map(p))];
		List<GenreDto> genreDtos = [..genres.Select(g => GenreDto.Map(g))];

		return new ()
		{
			VideoGame = videoGameDto,
			Platforms = platformDtos,
			Genres = genreDtos
		};
	}

	public async Task UpdateVideoGame(int id, VideoGameDto videoGameDto)
	{
		VideoGame videoGame = VideoGameDto.MapToVideoGame(videoGameDto);

		videoGame.Name = videoGame.Name.Trim();

		if (string.IsNullOrEmpty(videoGame.Name)) throw new ArgumentException($"Video game {id} name can not be empty");
		if (videoGame.Price < 0) throw new ArgumentOutOfRangeException($"Video game {id} has price < 0");
		if (videoGame.Genres.Count == 0) throw new ArgumentException($"Video game {id} genres can not be empty");
		if (videoGame.PlatformId == 0) throw new ArgumentException($"Video game {id} platform can not be empty");

		List<Platform> platforms = await _platformService.GetAllPlatforms();

		if (platforms.FindIndex(x => videoGame.PlatformId == x.Id) == -1) throw new ArgumentException($"Video game {id} has invalid platform");

		videoGame.Description = videoGame.Description.Trim();

		VideoGame? currentVideoGame = await _videoGameService.GetVideoGameById(id);

		if (currentVideoGame == null) throw new ItemNotFoundException($"Video game {id} not found.");

		await _videoGameService.UpdateVideoGame(currentVideoGame, videoGame);
	}
}