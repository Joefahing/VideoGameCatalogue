import { Component, computed, effect, inject, resource, Resource, signal } from '@angular/core';
import { EditVideoGameResult, VideoGameService } from '../../services/video-game.service';
import { firstValueFrom } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router } from '@angular/router';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Genre, Platform, VideoGame } from '../../types/video-game.model';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

function nonEmptyArray(control: AbstractControl): ValidationErrors | null {
  return Array.isArray(control.value) && control.value.length > 0 ? null : { required: true };
}

@Component({
  selector: 'app-browse-edit-page',
  imports: [
    ReactiveFormsModule,
    MatProgressSpinnerModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
  ],
  templateUrl: './browse-edit.page.html',
  styleUrl: './browse-edit.page.css',
})
export class BrowseEditPage {

  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private videoGameService = inject(VideoGameService);
  private formBuilder = inject(FormBuilder);

  private videoGameId: number = Number(this.route.snapshot.params['id']);

  public readonly minPrice: number = 0;
  public readonly maxPrice: number = 1_000_000;

  public videoGameResource: Resource<EditVideoGameResult | undefined> = resource({
    loader: () => firstValueFrom(this.videoGameService.getEditVideoGame(this.videoGameId))
  });

  public videoGame = computed<VideoGame | undefined>(() => this.videoGameResource.hasValue() ? this.videoGameResource.value().videoGame : undefined);
  public genres = computed<Genre[]>(() => this.videoGameResource.hasValue() ? this.videoGameResource.value()!.genres : []);
  public platforms = computed<Platform[]>(() => this.videoGameResource.hasValue() ? this.videoGameResource.value()!.platforms : []);

  public actionError = signal<string | null>(null);
  public isPending = signal<boolean>(false);

  public loadError = computed(() => this.getLoadErrorMessage(this.videoGameResource.error()));

  public form = this.formBuilder.group({
    name: this.formBuilder.control<string>('', Validators.required),
    description: this.formBuilder.control<string>(''),
    price: this.formBuilder.control<number>(0, [Validators.min(this.minPrice), Validators.max(this.maxPrice), Validators.required]),
    genres: this.formBuilder.control<number[]>([], nonEmptyArray),
    platform: this.formBuilder.control<number | null>(null, Validators.required),
  });

  constructor() {
    effect(() => {
      const game: VideoGame | undefined = this.videoGame();

      if (!game) return;

      this.form.patchValue({
        name: game.name,
        description: game.description,
        price: game.price,
        genres: game.genres.map(g => g.id),
        platform: game.platform.id,
      });
    });
  }

  private getLoadErrorMessage(error: unknown): string | null {
    if (!error) return null;

    if (error instanceof HttpErrorResponse) {
      if (error.status === 404) return 'Game not found.';
      if (error.status >= 500) return 'A server error occurred. Please try again later.';
      if (error.status >= 400) return 'Invalid request.';
    }

    return 'An unexpected error occurred.';
  }

  public async onDelete(): Promise<void> {
    
    if (this.isPending()) return;

    this.isPending.set(true);
    this.actionError.set(null);
    
    try {
      await firstValueFrom(this.videoGameService.deleteVideoGame(this.videoGameId));
      this.router.navigate(['/browse']);
    } catch (error: any) {
      this.actionError.set('An error occurred while deleting.');
    } finally {
      this.isPending.set(false);
    }
  }

  public async onSubmit(): Promise<void> {

    if (!this.form.valid || this.isPending()) return;

    const { name, description, price, genres, platform } = this.form.value;

    const updatedVideoGame: VideoGame = {
      id: this.videoGameId,
      name: name!,
      description: description ?? '',
      price: price!,
      picture: this.videoGame()?.picture ?? null,
      genres: this.genres().filter(g => genres!.includes(g.id)),
      platform: this.platforms().find(p => p.id === platform)!,
    };

    this.isPending.set(true);
    this.actionError.set(null);

    try {
      await firstValueFrom(this.videoGameService.updateVideoGame(this.videoGameId, updatedVideoGame));
      this.router.navigate(['/browse']);
    } catch (error: any) {
      this.actionError.set('An error occurred while saving.');
    } finally {
      this.isPending.set(false);
    }
  }
}
