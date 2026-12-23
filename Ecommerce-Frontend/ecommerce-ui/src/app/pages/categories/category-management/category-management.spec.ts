
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CategoryManagement } from './category-management';
import { CategoryApi } from '../../../services/category-api';
import { of, throwError } from 'rxjs';

describe('CategoryManagement', () => {

  let component: CategoryManagement;
  let fixture: ComponentFixture<CategoryManagement>;

  const mockCategories = [
    {
      categoryId: 1,
      categoryName: 'Electronics',
      description: 'Electronic products',
      isActive: true
    },
    {
      categoryId: 2,
      categoryName: 'Books',
      description: 'Books and novels',
      isActive: true
    }
  ];

  let mockCategoryApi: {
    getAllCategories: ReturnType<typeof vi.fn>;
    createCategory: ReturnType<typeof vi.fn>;
    updateCategory: ReturnType<typeof vi.fn>;
    deleteCategory: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {

    mockCategoryApi = {
      getAllCategories: vi.fn().mockReturnValue(of(mockCategories)),
      createCategory: vi.fn().mockReturnValue(of({})),
      updateCategory: vi.fn().mockReturnValue(of({})),
      deleteCategory: vi.fn().mockReturnValue(of({}))
    };

    await TestBed.configureTestingModule({
      imports: [CategoryManagement],
      providers: [
        {
          provide: CategoryApi,
          useValue: mockCategoryApi
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CategoryManagement);
    component = fixture.componentInstance;

    fixture.detectChanges();
    await fixture.whenStable();
  });

  // 1. Component creation
  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  // 2. Load categories
  it('should load categories', () => {
    expect(component.categories()).toEqual(mockCategories);
    expect(mockCategoryApi.getAllCategories).toHaveBeenCalled();
  });

  // 3. Loading state
  it('should set loading to false after loading categories', () => {
    expect(component.isLoading()).toBe(false);
  });

  // 4. Open Add Form
  it('should open add category form', () => {
    component.openAddForm();

    expect(component.showForm()).toBe(true);
    expect(component.isEditMode()).toBe(false);
    expect(component.selectedCategoryId()).toBeNull();
  });

  // 5. Open Edit Form
  it('should open edit category form', () => {
    component.openEditForm(mockCategories[0]);

    expect(component.showForm()).toBe(true);
    expect(component.isEditMode()).toBe(true);
    expect(component.selectedCategoryId()).toBe(1);
    expect(component.categoryForm.value.categoryName).toBe('Electronics');
  });

  // 6. Close Form
  it('should close the form', () => {
    component.openAddForm();
    component.closeForm();

    expect(component.showForm()).toBe(false);
  });

  // 7. Required field validation
  it('should reject an empty category name', () => {
    component.openAddForm();
    component.categoryForm.controls.categoryName.setValue('');

    component.saveCategory();

    expect(component.categoryForm.invalid).toBe(true);
    expect(mockCategoryApi.createCategory).not.toHaveBeenCalled();
  });

  // 8. Create Category
  it('should create a category successfully', () => {
    component.openAddForm();

    component.categoryForm.setValue({
      categoryName: 'Furniture',
      description: 'Home furniture',
      isActive: true
    });

    component.saveCategory();

    expect(mockCategoryApi.createCategory).toHaveBeenCalledWith({
      categoryName: 'Furniture',
      description: 'Home furniture'
    });

    expect(component.successMessage()).toBe(
      'Category created successfully.'
    );
  });

  // 9. Update Category
  it('should update a category successfully', () => {
    component.openEditForm(mockCategories[0]);

    component.categoryForm.patchValue({
      categoryName: 'Updated Electronics',
      description: 'Updated description',
      isActive: true
    });

    component.saveCategory();

    expect(mockCategoryApi.updateCategory).toHaveBeenCalledWith(1, {
      categoryName: 'Updated Electronics',
      description: 'Updated description',
      isActive: true
    });

    expect(component.successMessage()).toBe(
      'Category updated successfully.'
    );
  });

  // 10. Delete Category
  it('should delete a category after confirmation', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    component.deleteCategory(1);

    expect(mockCategoryApi.deleteCategory).toHaveBeenCalledWith(1);
    expect(component.successMessage()).toBe(
      'Category deleted successfully.'
    );
  });

  // 11. Cancel Delete
  it('should not delete a category when confirmation is cancelled', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    component.deleteCategory(1);

    expect(mockCategoryApi.deleteCategory).not.toHaveBeenCalled();
  });

  // 12. Handle API error
  it('should display an error when loading categories fails', () => {
    mockCategoryApi.getAllCategories.mockReturnValue(
      throwError(() => ({ status: 500 }))
    );

    component.loadCategories();

    expect(component.errorMessage()).toBe(
      'Unable to load categories. Please check your backend API.'
    );
    expect(component.isLoading()).toBe(false);
  });

});
