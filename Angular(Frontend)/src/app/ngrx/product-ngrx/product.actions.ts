import { createAction, props } from '@ngrx/store';
import { Product } from '../../models/product.models';

export const loadProducts = createAction('Loading Products...');
export const loadProductsSuccess = createAction(
  'Products Loading Successfully',
  props<{ products: Product[] }>()
);
export const loadProductsFailure = createAction(
  'Products Loading Failure',
  props<{ error: string }>()
);
