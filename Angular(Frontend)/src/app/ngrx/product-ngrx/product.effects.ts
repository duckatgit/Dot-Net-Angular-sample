import { inject, Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, mergeMap } from 'rxjs/operators';
import * as ProductActions from './product.actions';
import { of } from 'rxjs';
import { ProductsService } from '../../services/products.service';

@Injectable()
export class ProductsEffects {
  private service = inject(ProductsService);
  private actions$ = inject(Actions);
  loadUsers$ = createEffect(() =>
    this.actions$.pipe(
      ofType(ProductActions.loadProducts),
      mergeMap(() =>
        this.service.getProducts().pipe(
          map((response) => {
            const products = response.data.data.data ?  response.data.data.data: [];
            return ProductActions.loadProductsSuccess({ products });
          }),
          catchError((error) =>
            of(ProductActions.loadProductsFailure({ error }))
          )
        )
      )
    )
  );
}
