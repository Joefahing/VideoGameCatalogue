import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { VideoGameDto, VideoGameEditDto } from '../types/video-game-dto';
import { map, Observable } from 'rxjs';
import { Genre, Platform, VideoGame } from '../types/video-game.model';
import { VideoGameMapperService } from './video-game-mapper.service';
import { environment } from '../../environments/environment.development';

@Service()
export class VideoGameService {

	private readonly basePath: string = `${environment.apiBaseUrl}`;
	
	private httpClient: HttpClient = inject(HttpClient);

	public getAllVideoGames(): Observable<VideoGame[]>{
		return this.httpClient.get<VideoGameDto[]>(`${this.basePath}`)
			.pipe(map(dtos => dtos.map(dto => VideoGameMapperService.videoGameDtoToModel(dto))));
	}

	public getEditVideoGame(id: number):Observable<EditVideoGameResult> {
		return this.httpClient.get<VideoGameEditDto>(`${this.basePath}/${id}/edit`)
			.pipe(map(dto => ({
				videoGame: VideoGameMapperService.videoGameDtoToModel(dto.videoGame),
				genres: dto.genres.map(g => VideoGameMapperService.genreDtoToModel(g)),
				platforms: dto.platforms.map(p => VideoGameMapperService.platformDtoToModel(p))
			})));
	}

	public updateVideoGame(id: number, videoGame: VideoGame): Observable<void>
	{
		const videoGameDto: VideoGameDto = VideoGameMapperService.videoGameToDto(videoGame);
		return this.httpClient.put<void>(`${this.basePath}/${id}`, videoGameDto);
	}

	public deleteVideoGame(id: number): Observable<void>
	{
		return this.httpClient.delete<void>(`${this.basePath}/${id}`);
	}
}

export interface EditVideoGameResult {
	videoGame: VideoGame;
	genres: Genre[];
	platforms: Platform[];
}