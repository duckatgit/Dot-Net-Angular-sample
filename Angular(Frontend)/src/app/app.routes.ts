import { Routes } from '@angular/router';
import { provideEffects } from '@ngrx/effects';
import { UserEffects } from './ngrx/user-ngrx/user.effects';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'user',
    pathMatch: 'full',
  },

  {
    path: 'user',
    loadChildren: () =>
      import('./modules/user/user.routs').then((m) => m.routes),
  },

  {
    path: 'product',
    loadChildren: () =>
      import('./modules/product/product.routs').then((m) => m.routes),
  },
];
