
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';

import { ProductApi } from '../../services/product-api';
import { CategoryApi } from '../../services/category-api';

import { Product } from '../../models/product.model';
import { Category } from '../../services/category';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {

  private fb = inject(FormBuilder);
  private productApi = inject(ProductApi);
  private categoryApi = inject(CategoryApi);
  private cdr = inject(ChangeDetectorRef);

  products: Product[] = [];
  categories: Category[] = [];

  isLoading = false;
  isSaving = false;
  errorMessage = '';
  successMessage = '';

  showForm = false;
  isEditMode = false;
  selectedProductId: number | null = null;

  productForm = this.fb.group({
    productName: ['', [Validators.required, Validators.maxLength(150)]],
    description: ['', Validators.maxLength(1000)],
    price: [null as number | null, [Validators.required, Validators.min(0.01)]],
    categoryId: [null as number | null, [Validators.required, Validators.min(1)]],
    isActive: [true]
  });

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.productApi.getAllProducts().subscribe({
      next: (data) => {
        this.products = data;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Product loading error:', error);
        this.errorMessage = 'Unable to load products.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  loadCategories(): void {
    this.categoryApi.getAllCategories().subscribe({
      next: (data) => {
        this.categories = data.filter(category => category.isActive);
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Category loading error:', error);
        this.errorMessage = 'Unable to load categories.';
        this.cdr.markForCheck();
      }
    });
  }

  openAddForm(): void {
    this.isEditMode = false;
    this.selectedProductId = null;
    this.successMessage = '';
    this.errorMessage = '';

    this.productForm.reset({
      productName: '',
      description: '',
      price: null,
      categoryId: null,
      isActive: true
    });

    this.showForm = true;
  }

  openEditForm(product: Product): void {
    this.isEditMode = true;
    this.selectedProductId = product.productId;
    this.successMessage = '';
    this.errorMessage = '';

    this.productForm.patchValue({
      productName: product.productName,
      description: product.description,
      price: product.price,
      categoryId: product.categoryId,
      isActive: product.isActive
    });

    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
    this.productForm.reset();
  }

  saveProduct(): void {
    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    const formValue = this.productForm.getRawValue();

    const createDto = {
      productName: formValue.productName!.trim(),
      description: formValue.description || null,
      price: Number(formValue.price),
      categoryId: Number(formValue.categoryId)
    };

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.isEditMode) {

      this.productApi.createProduct(createDto).subscribe({
        next: () => {
          this.isSaving = false;
          this.showForm = false;
          this.successMessage = 'Product added successfully!';
          this.loadProducts();
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.isSaving = false;
          this.errorMessage =
            error.error?.message || 'Unable to add product.';
          this.cdr.markForCheck();
        }
      });

    } else if (this.selectedProductId !== null) {

      const updateDto = {
        ...createDto,
        isActive: formValue.isActive ?? true
      };

      this.productApi.updateProduct(
        this.selectedProductId,
        updateDto
      ).subscribe({
        next: () => {
          this.isSaving = false;
          this.showForm = false;
          this.successMessage = 'Product updated successfully!';
          this.loadProducts();
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.isSaving = false;
          this.errorMessage =
            error.error?.message || 'Unable to update product.';
          this.cdr.markForCheck();
        }
      });
    }
  }

  deleteProduct(product: Product): void {
    const confirmed = confirm(
      `Are you sure you want to delete ${product.productName}?`
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.productApi.deleteProduct(product.productId).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully!';
        this.loadProducts();
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Delete error:', error);
        this.errorMessage =
          error.error?.message || 'Unable to delete product.';
        this.cdr.markForCheck();
      }
    });
  }
}
