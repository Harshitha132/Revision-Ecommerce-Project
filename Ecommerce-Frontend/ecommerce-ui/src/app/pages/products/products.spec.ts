
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Products } from './products';
import { ProductApi } from '../../services/product-api';
import { CategoryApi } from '../../services/category-api';
import { Product } from '../../models/product.model';
import { of, throwError } from 'rxjs';

describe('Products', () => {

  let component: Products;
  let fixture: ComponentFixture<Products>;

  const mockProducts: Product[] = [
    {
      productId: 1,
      productName: 'Laptop',
      description: 'Gaming laptop',
      price: 55000,
      categoryId: 1,
      isActive: true,
      createdAt: '2026-12-01T10:00:00',
      updatedAt: null,
      categoryName: 'Electronics'
    },
    {
      productId: 2,
      productName: 'Book',
      description: 'Programming book',
      price: 500,
      categoryId: 2,
      isActive: true,
      createdAt: '2026-12-02T10:00:00',
      updatedAt: null,
      categoryName: 'Books'
    }
  ];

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
    },
    {
      categoryId: 3,
      categoryName: 'Inactive Category',
      description: 'Inactive category',
      isActive: false
    }
  ];

  let mockProductApi: {
    getAllProducts: ReturnType<typeof vi.fn>;
    createProduct: ReturnType<typeof vi.fn>;
    updateProduct: ReturnType<typeof vi.fn>;
    deleteProduct: ReturnType<typeof vi.fn>;
  };

  let mockCategoryApi: {
    getAllCategories: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {

    mockProductApi = {
      getAllProducts: vi.fn().mockReturnValue(of(mockProducts)),
      createProduct: vi.fn().mockReturnValue(of({})),
      updateProduct: vi.fn().mockReturnValue(of({})),
      deleteProduct: vi.fn().mockReturnValue(of({}))
    };

    mockCategoryApi = {
      getAllCategories: vi.fn().mockReturnValue(of(mockCategories))
    };

    await TestBed.configureTestingModule({
      imports: [Products],
      providers: [
        { provide: ProductApi, useValue: mockProductApi },
        { provide: CategoryApi, useValue: mockCategoryApi }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Products);
    component = fixture.componentInstance;

    fixture.detectChanges();
    await fixture.whenStable();
  });

  // 1. Component creation
  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  // 2. Load products
  it('should load products', () => {
    expect(component.products).toEqual(mockProducts);
    expect(mockProductApi.getAllProducts).toHaveBeenCalled();
  });

  // 3. Load active categories
  it('should load only active categories', () => {
    expect(component.categories.length).toBe(2);
    expect(component.categories.every(c => c.isActive)).toBe(true);
  });

  // 4. Loading state
  it('should set loading to false after loading products', () => {
    expect(component.isLoading).toBe(false);
  });

  // 5. Open Add Form
  it('should open add product form', () => {
    component.openAddForm();

    expect(component.showForm).toBe(true);
    expect(component.isEditMode).toBe(false);
    expect(component.selectedProductId).toBeNull();
  });

  // 6. Open Edit Form
  it('should open edit product form', () => {
    component.openEditForm(mockProducts[0]);

    expect(component.showForm).toBe(true);
    expect(component.isEditMode).toBe(true);
    expect(component.selectedProductId).toBe(1);
    expect(component.productForm.value.productName).toBe('Laptop');
  });

  // 7. Close Form
  it('should close the product form', () => {
    component.openAddForm();
    component.closeForm();

    expect(component.showForm).toBe(false);
  });

  // 8. Form validation
  it('should reject an invalid product form', () => {
    component.openAddForm();
    component.saveProduct();

    expect(component.productForm.invalid).toBe(true);
    expect(mockProductApi.createProduct).not.toHaveBeenCalled();
  });

  // 9. Create Product
  it('should create a product successfully', () => {
    component.openAddForm();

    component.productForm.setValue({
      productName: 'Mobile',
      description: 'Android smartphone',
      price: 20000,
      categoryId: 1,
      isActive: true
    });

    component.saveProduct();

    expect(mockProductApi.createProduct).toHaveBeenCalledWith({
      productName: 'Mobile',
      description: 'Android smartphone',
      price: 20000,
      categoryId: 1
    });

    expect(component.successMessage).toBe(
      'Product added successfully!'
    );
  });

  // 10. Update Product
  it('should update a product successfully', () => {
    component.openEditForm(mockProducts[0]);

    component.productForm.patchValue({
      productName: 'Updated Laptop',
      description: 'Updated gaming laptop',
      price: 60000,
      categoryId: 1,
      isActive: true
    });

    component.saveProduct();

    expect(mockProductApi.updateProduct).toHaveBeenCalledWith(1, {
      productName: 'Updated Laptop',
      description: 'Updated gaming laptop',
      price: 60000,
      categoryId: 1,
      isActive: true
    });

    expect(component.successMessage).toBe(
      'Product updated successfully!'
    );
  });

  // 11. Delete Product
  it('should delete a product after confirmation', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    component.deleteProduct(mockProducts[0]);

    expect(mockProductApi.deleteProduct).toHaveBeenCalledWith(1);

    expect(component.successMessage).toBe(
      'Product deleted successfully!'
    );
  });

  // 12. Cancel Delete
  it('should not delete a product when confirmation is cancelled', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    component.deleteProduct(mockProducts[0]);

    expect(mockProductApi.deleteProduct).not.toHaveBeenCalled();
  });

  // 13. Product loading error
  it('should display an error when product loading fails', () => {
    mockProductApi.getAllProducts.mockReturnValue(
      throwError(() => ({ status: 500 }))
    );

    component.loadProducts();

    expect(component.errorMessage).toBe('Unable to load products.');
    expect(component.isLoading).toBe(false);
  });

  // 14. Category loading error
  it('should display an error when category loading fails', () => {
    mockCategoryApi.getAllCategories.mockReturnValue(
      throwError(() => ({ status: 500 }))
    );

    component.loadCategories();

    expect(component.errorMessage).toBe('Unable to load categories.');
  });

});
