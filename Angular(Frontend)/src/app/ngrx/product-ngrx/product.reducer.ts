import { createReducer, on } from '@ngrx/store';
import * as ProductsActions from './product.actions';

export interface Product {
  id: string;
  productName: string;
  description: string;
  price: number;
  createdDate: string;
  lastModifiedDate: string | null;
  isDeleted: boolean;
}

export interface IProductsState {
  products: Product[];
  error: string | null;
}

const initialState: IProductsState = {
  products: [],
  error: null,
};

export const productReducer = createReducer(
  initialState,
  on(ProductsActions.loadProductsSuccess, (state, { products }) => {
    return { ...state, products, error: null };
  }),
  on(ProductsActions.loadProductsFailure, (state, { error }) => ({
    ...state,
    error,
  }))
);
