using Server.Entities;

namespace Server.DTOs;

public class PlatformDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public static PlatformDto Map(Platform entity)
    {
        return new()
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }
}
