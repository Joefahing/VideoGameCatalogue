export interface VideoGameEditDto {
	videoGame: VideoGameDto,
	genres: GenreDto[],
	platforms: PlatformDto[]
}

export interface VideoGameDto {
	id: number;
	name: string;
	description: string;
	price: number;
	picture: string | null;
	genres: GenreDto[];
	platform: PlatformDto;
}

export interface GenreDto {
	id: number;
	name: string;
}

export interface PlatformDto {
	id: number;
	name: string;
}