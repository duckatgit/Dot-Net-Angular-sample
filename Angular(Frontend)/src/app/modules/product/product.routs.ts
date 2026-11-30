import { Routes } from '@angular/router';
import { ProductListComponent } from './product-list/product-list.component';
import { ProductAddComponent } from './product-add/product-add.component';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full',
  },

  {
    path: 'list',
    component: ProductListComponent,
    title: 'Products List',
  },

  {
    path: 'add',
    title: 'Add Product',
    component: ProductAddComponent,
  },

  {
    path: 'edit/:id',
    title: 'Update Product',
    component: ProductAddComponent,
  },
];
