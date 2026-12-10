import { Service } from '@angular/core';


export interface Category {
  categoryId: number;
  categoryName: string;
  description: string|null;
  isActive: boolean;
}

export interface Category {
  categoryId: number;
  categoryName: string;
  description: string | null;
  isActive: boolean;
}

export interface CreateCategoryDto {
  categoryName: string;
  description: string | null;
}

export interface UpdateCategoryDto {
  categoryName: string;
  description: string | null;
  isActive: boolean;
}
