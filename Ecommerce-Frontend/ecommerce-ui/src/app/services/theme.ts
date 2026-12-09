
import { Injectable, signal } from '@angular/core';

export type Theme = 'light' | 'dark';

@Injectable({
  providedIn: 'root'
})
export class ThemeService {

  currentTheme = signal<Theme>('light');

  toggleTheme(): void {
    this.currentTheme.update(theme =>
      theme === 'light' ? 'dark' : 'light'
    );

    document.documentElement.setAttribute(
      'data-theme',
      this.currentTheme()
    );
  }

}
