import { ApplicationConfig, isDevMode, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { provideHttpClient } from '@angular/common/http';
import { provideState, provideStore } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';
import { userReducer } from './ngrx/user-ngrx/user.reducer';
import { UserEffects } from './ngrx/user-ngrx/user.effects';
import { provideStoreDevtools } from '@ngrx/store-devtools';
import { productReducer } from './ngrx/product-ngrx/product.reducer';
import { ProductsEffects } from './ngrx/product-ngrx/product.effects';

export const appConfig: ApplicationConfig = {
  providers: [
    provideHttpClient(),
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideAnimations(),
    provideAnimationsAsync(),
    provideStore({ user: userReducer, products: productReducer },),
    provideEffects(UserEffects ,ProductsEffects),
    provideStoreDevtools({ maxAge: 25, logOnly: !isDevMode() })
],
};



