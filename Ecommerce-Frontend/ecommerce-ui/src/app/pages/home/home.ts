import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Api } from '../../services/api';
import { CommonModule } from '@angular/common';
@Component({
  imports: [FormsModule, CommonModule],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home implements OnInit {

  storeName = 'E-Commerce Store';
  isButtonDisabled = false;
  userName = '';

weatherData = signal<any[]>([]);
  constructor(private api: Api) {}

  onShopNow() {
    alert('Welcome to our store!');
  }

  ngOnInit(): void {
    this.api.getWeatherForecast().subscribe({
      next: (data: any) => {
this.weatherData.set(data);        console.log('Backend Response:', data);
      },
      error: (error) => {
        console.error('API Error:', error);
      }
    });
  }
}