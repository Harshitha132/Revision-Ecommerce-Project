import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnInit,
  OnChanges,
  SimpleChanges,
  OnDestroy 
} from '@angular/core';

@Component({
  imports: [],
  selector: 'app-product-card',
  styleUrl: './product-card.css',
  templateUrl: './product-card.html',
})
export class ProductCard implements OnInit, OnChanges {
  @Input() productName: string = '';
  @Input() productPrice: number = 0;

  @Output() addToCart = new EventEmitter<string>();

  // Lifecycle Hook
  ngOnInit(): void {
    console.log('ProductCard component initialized');
    console.log('Product Name:', this.productName);
    console.log('Product Price:', this.productPrice);
  }

  // Add to Cart Event
  onAddToCart() {
    this.addToCart.emit(this.productName);
  }
  ngOnChanges(changes: SimpleChanges): void {
  console.log('Product input changed:', changes);
}
ngOnDestroy(): void {
  console.log('ProductCard component destroyed');
}
}