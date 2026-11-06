import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from './core/services/auth.service';
import { DOCUMENT } from '@angular/common';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';

type Theme = 'light' | 'dark';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, MatSlideToggleModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent {
  title = 'Video on Demand';
  readonly authService = inject(AuthService);
  private readonly document = inject(DOCUMENT);
  private readonly root = this.document.documentElement;

  readonly theme = signal<Theme>(this.getCurrentTheme());

  toggleTheme(): void {
    const next = this.getCurrentTheme() === 'dark' ? 'light' : 'dark';

    this.root.dataset['theme'] = next;
    this.theme.set(next);
    localStorage.setItem('vod-theme', next);
  }

  private getCurrentTheme(): Theme {
    const selected = this.root.dataset['theme'];

    if (selected === 'light' || selected === 'dark') {
      return selected;
    }

    const scheme = getComputedStyle(this.root).colorScheme;

    return scheme === 'dark' ||
      (scheme === 'light dark' &&
        matchMedia('(prefers-color-scheme: dark)').matches)
      ? 'dark'
      : 'light';
  }
}
