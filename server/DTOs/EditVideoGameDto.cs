namespace Server.DTOs;

public class EditVideoGameDto
{
    public VideoGameDto? VideoGame { get; set; }
    public List<GenreDto> Genres { get; set; } = [];
    public List<PlatformDto> Platforms { get; set; } = [];
}
