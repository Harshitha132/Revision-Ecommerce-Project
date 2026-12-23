
import { Routes } from '@angular/router';

import { Layout } from './shared/layout/layout';
import { Dashboard } from './pages/dashboard/dashboard';
import { CategoryManagement } from './pages/categories/category-management/category-management';
import { Products } from './pages/products/products';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';

export const routes: Routes = [
  {
    path: 'login',
    component: Login
  },
  {
    path: 'register',
    component: Register
  },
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
