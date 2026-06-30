using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Services;

namespace Server.Interface;


[Route("api/[controller]")]
[ApiController]
public class VideoGamesController(IVideoGameApplicationService videoGameApplicationService) : ControllerBase
{
	private readonly IVideoGameApplicationService _videoGameApplicationService = videoGameApplicationService;

	[HttpGet("{id}/edit")]
	public async Task<ActionResult<EditVideoGameDto>> EditVideoGameByID([FromRoute] int id)
	{
		return await _videoGameApplicationService.GetEditVideoGame(id);
	}

	[HttpGet]
	public async Task<ActionResult<List<VideoGameDto>>> GetAllVideoGames()
	{
		return await _videoGameApplicationService.GetAllVideoGame();
	}

	[HttpDelete("{id}")]
	public async Task<ActionResult> DeleteVideoGame([FromRoute] int id)
	{
		await _videoGameApplicationService.DeleteVideoGame(id);
		return NoContent();
	}

	[HttpPut("{id}")]
	public async Task<ActionResult> UpdateVideoGame([FromRoute] int id, [FromBody] VideoGameDto videoGameDto)
	{
		await _videoGameApplicationService.UpdateVideoGame(id, videoGameDto);

		return NoContent();
	}
}