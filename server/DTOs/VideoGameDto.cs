using Server.Entities;

namespace Server.DTOs;

public class VideoGameDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Picture { get; set; }
    public decimal Price { get; set; }
    public List<GenreDto> Genres { get; set; } = [];
    public PlatformDto? Platform { get; set; }

    public static VideoGameDto Map(VideoGame entity)
    {
        return new() {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Picture = entity.Picture,
            Price = entity.Price,
            Genres = [.. entity.Genres.Select(g => GenreDto.Map(g))],
            Platform = entity.Platform != null ? PlatformDto.Map(entity.Platform) : null
        };
    }

    public static VideoGame MapToVideoGame(VideoGameDto dto)
    {
        return new VideoGame
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            Picture = dto.Picture,
            Price = dto.Price,
            PlatformId = dto.Platform?.Id ?? 0,
            Genres = [..dto.Genres.Select(g => new Genre { Id = g.Id })]
        };
    }
}
