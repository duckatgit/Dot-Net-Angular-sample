import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import {
  ApiResponse,
  IProductPayload,
  Product,
} from '../../../models/product.models';
import { ProductsService } from '../../../services/products.service';
import { NumberOnlyDirective } from '../../../directive/number-only.directive';
import { SnackbarService } from '../../../services/snackbar.service';

@Component({
  selector: 'app-product-add',
  standalone: true,
  templateUrl: './product-add.component.html',
  styleUrl: './product-add.component.css',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    NumberOnlyDirective,
  ],
})
export class ProductAddComponent {
  productForm!: FormGroup;
  private unsubscribe$ = new Subject<void>();
  id!: string;
  isSubmitting = false;
  constructor(
    private fb: FormBuilder,
    private router: Router,
    private route: ActivatedRoute,
    readonly service: ProductsService,
    private snackbar:SnackbarService
  ) {}

  ngOnInit(): void {
    this.createProductForm();
    this.route.params.pipe(takeUntil(this.unsubscribe$)).subscribe((params) => {
      this.id = params['id'];
      if (this.id) {
        this.loadProduct(this.id);
      }
    });
  }

  private createProductForm(): void {
    this.productForm = this.fb.group({
      productName: ['', Validators.required],
      price: ['', [Validators.required]],
      description: ['', Validators.required],
    });
  }

  loadProduct(id: string): void {
    this.service.getProductById(id).subscribe(
      (response) => {
        if (response) {
          const product = response[0];
          this.productForm.patchValue({
            productName: product.productName,
            price: product.price,
            description: product.description,
          });
        } else {
          this.snackbar.error("Something went wrong")
         
        }
      },
      (error) => {
        this.snackbar.error('An error occurred while fetching the product.')
        console.error(error, 'An error occurred while fetching the product.');
      }
    );
  }

  cancel(): void {
    this.router.navigate(['/product']);
  }

  onSubmit(): void {
    if (this.productForm.valid) {
      const payload: IProductPayload = this.productForm.value;
      if (this.id) {
        payload.id = this.id;
      }
      this.isSubmitting = true;
      this.service.addUpdateProduct(payload).subscribe({
        next: (response) => {
          if (
            response &&
            response.success &&
            response.data.data.statusCode === 200
          ) {
            this.router.navigate(['/product']);
            if (!this.id) {
            this.snackbar.success("Product Created Successfully")
            } else {
              this.snackbar.success("Product Updated Successfully")
            }
          } else {
            console.error();
            this.snackbar.error("'An error occurred while Creating Product.'")
          }
        },
        error: (err) => {
          this.snackbar.error("'An error occurred while Creating the product.'")
        },
        complete: () => {
          this.isSubmitting = false;
        },
      });
    } else {
      this.snackbar.error("'Please fill all the required fields'");
      console.error('Form is invalid');
    }
  }
}
