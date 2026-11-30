import { createFeatureSelector, createSelector } from '@ngrx/store';
import { IProductsState } from './product.reducer';

export const selectProductState =
  createFeatureSelector<IProductsState>('products');

export const selectAllProducts = createSelector(
  selectProductState,
  (state: IProductsState) => state.products
);
