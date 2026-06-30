namespace Server.Entities;

public class VideoGame
{
	public int Id {get; set;}
	public string Name {get; set;} = string.Empty;
	public string Description {get; set;} = string.Empty;
	public string? Picture {get; set;}
	public Decimal Price {get; set;}
	public DateTime CreatedDate {get; set;}
	public DateTime LastModifiedDate {get; set;}
	public int PlatformId {get; set;}
	public Platform? Platform {get; set;}
	public ICollection<Genre> Genres {get; set;} = [];
}