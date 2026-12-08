import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class Api {

  constructor(private http: HttpClient) {}

  getWeatherForecast() {
    return this.http.get(
      'http://localhost:5000/WeatherForecast'
    );
  }
}