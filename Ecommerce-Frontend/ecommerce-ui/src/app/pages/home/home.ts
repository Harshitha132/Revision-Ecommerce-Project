import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {
  storeName = 'E-Commerce Store';
  isButtonDisabled = false;
  userName = '';

  onShopNow() {
    alert('Welcome to our store!');
  }
}