import { ApplicationConfig } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, withHashLocation } from '@angular/router';
import { routes } from './app.routes';
import { authInterceptor } from './core/auth';
import { demoInterceptor } from './core/demo.interceptor';
import { DEMO_MODE } from './core/mode';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes, ...(DEMO_MODE ? [withHashLocation()] : [])),
    provideHttpClient(withInterceptors(DEMO_MODE ? [authInterceptor, demoInterceptor] : [authInterceptor]))
  ]
};
