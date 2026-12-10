
import { Component, OnInit, inject, signal } from '@angular/core';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators
} from '@angular/forms';
import { finalize } from 'rxjs';

import { CategoryApi } from '../../../services/category-api';
import {
  Category,
  CreateCategoryDto,
  UpdateCategoryDto
} from '../../../services/category';

@Component({
  selector: 'app-category-management',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './category-management.html',
  styleUrl: './category-management.css'
})
export class CategoryManagement implements OnInit {

  private categoryApi = inject(CategoryApi);
  private fb = inject(FormBuilder);

  // Data
  categories = signal<Category[]>([]);

  // Loading states
  isLoading = signal<boolean>(false);
  isSaving = signal<boolean>(false);
  deletingId = signal<number | null>(null);

  // Messages
  errorMessage = signal<string>('');
  successMessage = signal<string>('');

  // Form states
  showForm = signal<boolean>(false);
  isEditMode = signal<boolean>(false);
  selectedCategoryId = signal<number | null>(null);

  categoryForm = this.fb.group({
    categoryName: [
      '',
      [Validators.required, Validators.maxLength(100)]
    ],
    description: [
      '',
      [Validators.maxLength(500)]
    ],
    isActive: [true]
  });

  ngOnInit(): void {
    this.loadCategories();
  }

  // Load all categories
  loadCategories(): void {

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.categoryApi.getAllCategories()
      .pipe(
        finalize(() => this.isLoading.set(false))
      )
      .subscribe({
        next: (data) => {
          this.categories.set(data);
        },
        error: (error) => {
          console.error('Loading categories failed:', error);
          this.errorMessage.set(
            'Unable to load categories. Please check your backend API.'
          );
        }
      });
  }

  // Open Add Form
  openAddForm(): void {

    this.isEditMode.set(false);
    this.selectedCategoryId.set(null);

    this.categoryForm.reset({
      categoryName: '',
      description: '',
      isActive: true
    });

    this.errorMessage.set('');
    this.successMessage.set('');
    this.showForm.set(true);
  }

  // Open Edit Form
  openEditForm(category: Category): void {

    this.isEditMode.set(true);
    this.selectedCategoryId.set(category.categoryId);

    this.categoryForm.patchValue({
      categoryName: category.categoryName,
      description: category.description ?? '',
      isActive: category.isActive
    });

    this.errorMessage.set('');
    this.successMessage.set('');
    this.showForm.set(true);
  }

  // Close Form
  closeForm(): void {

    if (this.isSaving()) {
      return;
    }

    this.showForm.set(false);
    this.categoryForm.reset();
    this.errorMessage.set('');
  }

  // Save Category
  saveCategory(): void {

    if (this.isSaving()) {
      return;
    }

    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }

    const formValue = this.categoryForm.getRawValue();

    const categoryName = (formValue.categoryName ?? '').trim();
    const description = (formValue.description ?? '').trim();

    if (!categoryName) {
      this.categoryForm.controls.categoryName.setErrors({
        required: true
      });
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    if (this.isEditMode()) {

      const id = this.selectedCategoryId();

      if (id === null) {
        this.isSaving.set(false);
        this.errorMessage.set('Invalid category ID.');
        return;
      }

      const updateData: UpdateCategoryDto = {
        categoryName,
        description: description || null,
        isActive: formValue.isActive ?? true
      };

      this.categoryApi.updateCategory(id, updateData)
        .pipe(
          finalize(() => this.isSaving.set(false))
        )
        .subscribe({
          next: () => {
            this.showForm.set(false);
            this.successMessage.set('Category updated successfully.');
            this.loadCategories();
          },
          error: (error) => {
            console.error('Update category failed:', error);
            this.errorMessage.set(this.getErrorMessage(error));
          }
        });

    } else {

      const createData: CreateCategoryDto = {
        categoryName,
        description: description || null
      };

      this.categoryApi.createCategory(createData)
        .pipe(
          finalize(() => this.isSaving.set(false))
        )
        .subscribe({
          next: () => {
            this.showForm.set(false);
            this.categoryForm.reset();
            this.successMessage.set('Category created successfully.');
            this.loadCategories();
          },
          error: (error) => {
            console.error('Create category failed:', error);
            this.errorMessage.set(this.getErrorMessage(error));
          }
        });
    }
  }

  // Delete Category
  deleteCategory(id: number): void {

    if (this.deletingId() !== null) {
      return;
    }

    const confirmed = confirm(
      'Are you sure you want to delete this category?'
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage.set('');
    this.successMessage.set('');
    this.deletingId.set(id);

    this.categoryApi.deleteCategory(id)
      .pipe(
        finalize(() => this.deletingId.set(null))
      )
      .subscribe({
        next: () => {
          this.successMessage.set('Category deleted successfully.');
          this.loadCategories();
        },
        error: (error) => {
          console.error('Delete category failed:', error);
          this.errorMessage.set(this.getErrorMessage(error));
        }
      });
  }

  // Extract backend error message
  private getErrorMessage(error: any): string {

    const backendMessage =
      error?.error?.message ||
      error?.error?.title;

    if (error?.status === 409) {
      return backendMessage ||
        'This category already exists or cannot be modified.';
    }

    if (error?.status === 0) {
      return 'Cannot connect to the backend. Please check whether the API is running.';
    }

    if (error?.status === 400) {
      return backendMessage || 'Please check the entered details.';
    }

    if (error?.status >= 500) {
      return 'A server error occurred. Please try again.';
    }

    return backendMessage || 'Something went wrong. Please try again.';
  }
}
