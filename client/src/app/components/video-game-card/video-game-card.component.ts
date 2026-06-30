import { Component, input, InputSignal } from '@angular/core';
import { VideoGame } from '../../types/video-game.model';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-video-game-card',
  imports: [MatCardModule],
  templateUrl: './video-game-card.component.html',
  styleUrl: './video-game-card.component.css',
})
export class VideoGameCardComponent {
  
  public videoGame: InputSignal<VideoGame> = input.required<VideoGame>();
}
