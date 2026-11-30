import { Routes } from '@angular/router';
import { UserListComponent } from './user-list/user-list.component';
import { UserAddComponent } from './user-add/user-add.component';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full',
  },

  {
    path: 'list',
    component: UserListComponent,
    title: 'User List',
  },

  {
    path: 'add',
    title: 'Add User',
    loadComponent: () =>
      import('./user-add/user-add.component').then((m) => m.UserAddComponent),
  },
  {
    path: 'edit/:id',
    title: 'Update User',
    component: UserAddComponent,
  },
];
