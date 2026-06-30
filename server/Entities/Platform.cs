namespace Server.Entities;

public class Platform
{
	public int Id {get; set;}
	public string Name {get; set;} = string.Empty;
	public ICollection<VideoGame> VideoGames {get; set;} = [];
}