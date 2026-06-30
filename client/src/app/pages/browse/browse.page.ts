import { Component, computed, inject, resource } from '@angular/core';
import { VideoGameService } from '../../services/video-game.service';
import { firstValueFrom } from 'rxjs';
import { VideoGame } from '../../types/video-game.model';
import { VideoGameCardComponent } from '../../components/video-game-card/video-game-card.component';
import { Router } from '@angular/router';
import { MatProgressSpinner } from "@angular/material/progress-spinner";
import { MatIcon } from "@angular/material/icon";
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-browse-page',
  imports: [VideoGameCardComponent, MatProgressSpinner, MatIcon],
  templateUrl: './browse.page.html',
  styleUrl: './browse.page.css',
})
export class BrowsePage {
  
  private videoGameService: VideoGameService = inject(VideoGameService);
  private router = inject(Router);

  public videoGamesResource = resource<VideoGame[], undefined>({
    loader: () => firstValueFrom(this.videoGameService.getAllVideoGames())
  });

  public loadError = computed(() => this.getLoadErrorMessage(this.videoGamesResource.error()));

  private getLoadErrorMessage(error: unknown): string | null {
    if (!error) return null;

    if (error instanceof HttpErrorResponse) {
      if (error.status >= 500) return 'A server error occurred. Please try again later.';
      if (error.status >= 400) return 'Invalid request.';
    }

    return 'An unexpected error occurred.';
  }

  public onCardClicked(videoGame: VideoGame) {
    this.router.navigate(['browse', videoGame.id, 'edit']);
  }
}
