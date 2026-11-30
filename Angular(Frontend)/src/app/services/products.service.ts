import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, map, Observable, of } from 'rxjs';
import {
  ApiResponse,
  ICombinedResponse,
  IProductPayload,
  Product,
} from '../models/product.models';
import { SnackbarService } from './snackbar.service';

@Injectable({
  providedIn: 'root',
})
export class ProductsService {
  baseUrl = 'https://localhost:44374/api/';
  constructor(private http: HttpClient, private snackbar:SnackbarService) {}

  getProducts(): Observable<ApiResponse<Product>> {
    return this.http.get<ApiResponse<Product>>(
      `${this.baseUrl}Product/get-all-products`
    );
  }

  getProductById(id: string): Observable<Product[]> {
    return this.http
      .get<ICombinedResponse>(
        `${this.baseUrl}Product/get-product-by-id?id=${id}`
      )
      .pipe(
        map((response) => {
          if (response.success && response.data?.data) {
            return [response.data.data.data];
          } else {
            this.snackbar.error("Something went wrong")
            console.error('Error in response:', response.errors);
            return [];
          }
        }),
        catchError((error) => {
          this.snackbar.error("Something went wrong")
          console.error('Error fetching user data:', error);
          return of([]);
        })
      );
  }

  addUpdateProduct(product: IProductPayload): Observable<ApiResponse<Product>> {
    return this.http.post<ApiResponse<Product>>(
      `${this.baseUrl}Product/add-update-product`,
      product
    );
  }

  deleteProduct(id: string): Observable<any> {
    return this.http.delete<any>(
      `${this.baseUrl}Product/delete-product?id=${id}`
    );
  }
}
