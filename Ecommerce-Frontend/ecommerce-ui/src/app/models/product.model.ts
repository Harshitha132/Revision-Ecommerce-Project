
export interface Product {
  productId: number;
  categoryId: number;
  productName: string;
  description: string | null;
  price: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
  categoryName: string | null;
}

export interface CreateProductDto {
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
}

export interface UpdateProductDto {
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
  isActive: boolean;
}
