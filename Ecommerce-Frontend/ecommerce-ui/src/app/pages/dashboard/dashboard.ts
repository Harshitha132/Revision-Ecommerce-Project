
import { Component, AfterViewInit, OnDestroy } from '@angular/core';
import { Chart, registerables } from 'chart.js';

Chart.register(...registerables);

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements AfterViewInit, OnDestroy {

  private salesChart?: Chart;

  ngAfterViewInit(): void {
    this.createSalesChart();
  }

  createSalesChart(): void {
    const canvas = document.getElementById('salesChart') as HTMLCanvasElement;

    if (!canvas) return;

    this.salesChart = new Chart(canvas, {
      type: 'line',

      data: {
        labels: [
          'January',
          'February',
          'March',
          'April',
          'May',
          'June'
        ],

        datasets: [{
          label: 'Monthly Sales',
          data: [20000, 35000, 28000, 45000, 38000, 55000],
          borderColor: '#4f46e5',
          backgroundColor: 'rgba(79, 70, 229, 0.12)',
          borderWidth: 3,
          fill: true,
          tension: 0.4
        }]
      },

      options: {
        responsive: true,
        maintainAspectRatio: false,

        plugins: {
          legend: {
            display: true
          }
        },

        scales: {
          y: {
            beginAtZero: true,
            ticks: {
              callback: (value) => '₹' + Number(value).toLocaleString('en-IN')
            }
          }
        }
      }
    });
  }

  ngOnDestroy(): void {
    this.salesChart?.destroy();
  }
}
