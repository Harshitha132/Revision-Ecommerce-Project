import { Component } from '@angular/core';
import { ProductCard } from '../../components/product-card/product-card';
@Component({
  imports: [ProductCard],
  selector: 'app-products',
  styleUrl: './products.css',
  templateUrl: './products.html',
})
export class Products {
  onProductAdded(productName: string) {
  alert(productName + ' added to cart!');
}
}
