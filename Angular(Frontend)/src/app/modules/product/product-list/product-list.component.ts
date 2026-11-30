import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, ViewChild } from '@angular/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { Store } from '@ngrx/store';
import { selectAllProducts } from '../../../ngrx/product-ngrx/product.selectors';
import { loadProducts } from '../../../ngrx/product-ngrx/product.actions';
import { Product } from '../../../models/product.models';
import { IProductConstant } from '../../../constrants/product.constant';
import { ProductsService } from '../../../services/products.service';
import { SnackbarService } from '../../../services/snackbar.service';
import { DeleteConfirmationComponent } from '../../../shared/delete-confirmation/delete-confirmation.component';
import { MatDialog } from '@angular/material/dialog';

@Component({
  selector: 'app-product-list',
  standalone: true,
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.css',
  imports: [
    CommonModule,
    RouterLink,
    MatFormFieldModule,
    MatInputModule,
    MatInputModule,
    MatTableModule,
    MatIconModule,
    MatSortModule,
    MatPaginatorModule,
  ],
})
export class ProductListComponent implements OnInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort | null;

  dataSource = new MatTableDataSource<Product>();
  displayedColumns = IProductConstant.DisplayedColumn;

  stores = inject(Store<{ products: Product[] }>);
  readonly service = inject(ProductsService);
  private snackbar = inject(SnackbarService);
  public dialog = inject(MatDialog);
  productsList$ = this.stores.select(selectAllProducts);

  ngOnInit(): void {
    this.stores.dispatch(loadProducts());
    this.productsList$.subscribe((data) => {
      if (data) {
        this.dataSource.data = data;
      }
    });
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  calculateSerialNumber(index: number): number {
    return (this.paginator?.pageIndex * this.paginator?.pageSize) + index + 1;
  }

  applyFilter(event: Event): void {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();

    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

  deleteProduct(id: string): void {
    const dialogRef = this.dialog.open(DeleteConfirmationComponent, {
      width: '350px',
      disableClose: true,
      data: {
        title: 'Delete this product?',
        content: 'You want to remove this product?',
      },
    });
    dialogRef.afterClosed().subscribe(async (response: boolean) => {
      if (response === true) {
        this.service.deleteProduct(id).subscribe({
          next: (data) => {
            if (data.success === true) {
              this.stores.dispatch(loadProducts());
              this.snackbar.success('Product Deleted Successfull');
            } else {
              this.snackbar.success(data.message);
            }
          },
          error: (err) => {
            this.snackbar.error('Something went wrong');
          },
        });
      }
    });
    
  }
}
