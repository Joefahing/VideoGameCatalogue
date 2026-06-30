
using Microsoft.EntityFrameworkCore;
using Server.Entities;

namespace Server.Database;

public class VideoGameDbContext: DbContext
{
	public VideoGameDbContext(DbContextOptions<VideoGameDbContext> options): base(options){}

	public DbSet<VideoGame> VideoGames {get; set;}
	public DbSet<Platform> Platforms {get; set;}
	public DbSet<Genre> Genres {get; set;}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<VideoGame>(entity =>
		{
			entity.Property(v => v.Name)
				.HasMaxLength(250);
			
			entity.Property(v => v.Price)
				.HasColumnType("decimal(10, 4)");

			entity.Property(v => v.CreatedDate)
				.HasDefaultValueSql("GETUTCDATE()");
			
			entity.Property(v => v.LastModifiedDate)
				.HasDefaultValueSql("GETUTCDATE()");

			entity.ToTable(t =>
			{
				t.HasCheckConstraint("CK_VideoGame_Price", "[Price] >= 0");
				t.HasCheckConstraint("CK_VideoGame_Name", "LEN(TRIM([Name])) > 0");
			});
		});

		modelBuilder.Entity<Platform>()
			.HasMany(p => p.VideoGames)
			.WithOne(v => v.Platform)
			.HasForeignKey(v => v.PlatformId);

		modelBuilder.Entity<VideoGame>()
			.HasMany(v => v.Genres)
			.WithMany(g => g.VideoGames)
			.UsingEntity(j =>
			{
				j.ToTable("VideoGameGenres");
				
				j.HasData(
					new { VideoGamesId = 1, GenresId = 1 },
					new { VideoGamesId = 1, GenresId = 2 },
					new { VideoGamesId = 2, GenresId = 3 },
					new { VideoGamesId = 3, GenresId = 4 },
					new { VideoGamesId = 4, GenresId = 1 },
					new { VideoGamesId = 4, GenresId = 2 },
					new { VideoGamesId = 5, GenresId = 1 },
					new { VideoGamesId = 6, GenresId = 3 },
					new { VideoGamesId = 7, GenresId = 2 },
					new { VideoGamesId = 8, GenresId = 1 },
					new { VideoGamesId = 8, GenresId = 2 },
					new { VideoGamesId = 9, GenresId = 4 },
					new { VideoGamesId = 10, GenresId = 1 },
					new { VideoGamesId = 11, GenresId = 3 },
					new { VideoGamesId = 12, GenresId = 4 },
					new { VideoGamesId = 13, GenresId = 1 },
					new { VideoGamesId = 13, GenresId = 2 }
				);
			});

		modelBuilder.Entity<Platform>(entity =>
		{
			entity.Property(v => v.Name)
				.HasMaxLength(250);

			entity.ToTable(t => t.HasCheckConstraint("CK_Platform_Name", "LEN(TRIM([Name])) > 0"));
		});

		modelBuilder.Entity<Genre>(entity =>
		{
			entity.Property(v => v.Name)
				.HasMaxLength(50);

			entity.ToTable(t => t.HasCheckConstraint("CK_Genre_Name", "LEN(TRIM([Name])) > 0"));
		});

		modelBuilder.Entity<Platform>().HasData(
			new Platform { Id = 1, Name = "PC" },
			new Platform { Id = 2, Name = "PlayStation 5" },
			new Platform { Id = 3, Name = "Xbox Series X" },
			new Platform { Id = 4, Name = "Nintendo Switch" }
		);

		modelBuilder.Entity<Genre>().HasData(
			new Genre { Id = 1, Name = "Action" },
			new Genre { Id = 2, Name = "RPG" },
			new Genre { Id = 3, Name = "Sports" },
			new Genre { Id = 4, Name = "Strategy" }
		);

		modelBuilder.Entity<VideoGame>().HasData(
			new VideoGame { Id = 1,  Name = "The Witcher 3",               Description = "Open-world RPG set in a dark fantasy universe.",              Price = 39.99m, PlatformId = 1, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 2,  Name = "FIFA 24",                     Description = "The latest installment in the FIFA football series.",          Price = 59.99m, PlatformId = 2, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 3,  Name = "Civilization VI",              Description = "Turn-based strategy game where you build an empire.",         Price = 29.99m, PlatformId = 1, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 4,  Name = "God of War",                  Description = "Norse mythology action-adventure following Kratos and Atreus.", Price = 49.99m, PlatformId = 2, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 5,  Name = "Halo Infinite",               Description = "First-person shooter continuing the Master Chief saga.",       Price = 39.99m, PlatformId = 3, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 6,  Name = "NBA 2K24",                    Description = "Realistic basketball simulation with career and online modes.", Price = 59.99m, PlatformId = 3, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 7,  Name = "Elden Ring",                  Description = "Vast open-world RPG created with George R.R. Martin.",        Price = 59.99m, PlatformId = 1, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 8,  Name = "Devil May Cry 5",             Description = "Stylish action game featuring multiple demon hunters.",        Price = 29.99m, PlatformId = 1, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 9,  Name = "Age of Empires IV",           Description = "Historical real-time strategy spanning multiple civilisations.", Price = 39.99m, PlatformId = 1, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 10, Name = "Spider-Man 2",                Description = "Action game featuring both Peter Parker and Miles Morales.",   Price = 69.99m, PlatformId = 2, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 11, Name = "EA Sports FC 25",             Description = "Next generation football simulation from EA Sports.",           Price = 59.99m, PlatformId = 4, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 12, Name = "Mario + Rabbids Kingdom Battle", Description = "Turn-based strategy crossover featuring Mario characters.", Price = 24.99m, PlatformId = 4, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) },
			new VideoGame { Id = 13, Name = "Zelda: Tears of the Kingdom", Description = "Open-world adventure sequel with expanded building mechanics.", Price = 59.99m, PlatformId = 4, CreatedDate = new DateTime(2024, 1, 1), LastModifiedDate = new DateTime(2024, 1, 1) }
		);
	}
}