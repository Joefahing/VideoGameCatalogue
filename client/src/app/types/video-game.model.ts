export interface Genre {
	id: number;
	name: string;
}

export interface Platform {
	id: number;
	name: string;
}

export interface VideoGame {
	id: number;
	name: string;
	description: string;
	picture: string | null;
	price: number;
	genres: Genre[];
	platform: Platform;
}