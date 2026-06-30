import { GenreDto, PlatformDto, VideoGameDto } from '../types/video-game-dto';
import { Genre, Platform, VideoGame } from '../types/video-game.model';

export class VideoGameMapperService {

	public static genreDtoToModel(dto: GenreDto): Genre {
		return { id: dto.id, name: dto.name };
	}

	public static platformDtoToModel(dto: PlatformDto): Platform {
		return { id: dto.id, name: dto.name };
	}

	public static videoGameDtoToModel(dto: VideoGameDto): VideoGame {
		return {
			id: dto.id,
			name: dto.name,
			description: dto.description,
			picture: dto.picture,
			price: dto.price,
			genres: dto.genres.map(g => this.genreDtoToModel(g)),
			platform: this.platformDtoToModel(dto.platform),
		};
	}

	public static videoGameToDto(videoGame: VideoGame): VideoGameDto {
		return {
			id: videoGame.id,
			name: videoGame.name,
			description: videoGame.description,
			price: videoGame.price,
			picture: videoGame.picture,
			genres: videoGame.genres.map(g => ({ id: g.id, name: g.name })),
			platform: { id: videoGame.platform.id, name: videoGame.platform.name },
		};
	}
}
