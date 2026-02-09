import { ApplicationConfig, provideZonelessChangeDetection } from '@angular/core'; // Removed 'Experimental'
import { provideRouter } from '@angular/router';
import { provideHttpClient, withFetch } from '@angular/common/http';
import { routes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(), // Clean and stable!
    provideRouter(routes),
    provideHttpClient(withFetch())
  ]
};