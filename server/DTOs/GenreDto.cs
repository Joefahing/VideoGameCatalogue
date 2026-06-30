using Server.Entities;

namespace Server.DTOs;

public class GenreDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public static GenreDto Map(Genre entity)
    {
        return new ()
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }
}
