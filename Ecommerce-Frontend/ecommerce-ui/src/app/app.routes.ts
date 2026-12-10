
import { Routes } from '@angular/router';

import { Layout } from './shared/layout/layout';
import { Dashboard } from './pages/dashboard/dashboard';
import { CategoryManagement } from './pages/categories/category-management/category-management';
import { Products } from './pages/products/products';

export const routes: Routes = [
  {
    path: '',
    component: Layout,
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        component: Dashboard
      },
      {
        path: 'categories',
        component: CategoryManagement
      },
      {
        path: 'products',
        component: Products
      }
    ]
  }
];
