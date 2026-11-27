import { Component, signal, ElementRef, ViewChild, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import Chart from 'chart.js/auto';

interface WeeklyFleetScore {
  weekStart: string;
  averageScore: number | null;
}

interface EventTypeCount {
  type: string;
  count: number;
}

interface DashboardCharts {
  weeklyFleetScores: WeeklyFleetScore[];
  eventsByType: EventTypeCount[];
}

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnDestroy {
  protected readonly title = signal('SafeDrive');
  protected readonly loading = signal(false);
  protected readonly error = signal('');
  protected readonly authenticated = signal(false);
  protected readonly totalEvents = signal(0);
  protected readonly missingWeeks = signal(0);

  protected email = '';
  protected password = '';

  private token = '';
  private lineChart?: Chart;
  private barChart?: Chart;

  @ViewChild('lineCanvas', { static: true })
  private lineCanvas!: ElementRef<HTMLCanvasElement>;

  @ViewChild('barCanvas', { static: true })
  private barCanvas!: ElementRef<HTMLCanvasElement>;

  protected async login(): Promise<void> {
    if (this.loading()) return;

    this.loading.set(true);
    this.error.set('');

    try {
      const response = await fetch('/api/Auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          email: this.email,
          password: this.password
        })
      });

      if (!response.ok) {
        throw new Error('Login failed. Check your credentials.');
      }

      const auth = await response.json();

      if (!auth.token) {
        throw new Error('Authentication token was not received.');
      }

      this.token = auth.token;
      this.password = '';

      await this.loadCharts();
      this.authenticated.set(true);
    } catch (error) {
      this.token = '';
      this.authenticated.set(false);
      this.destroyCharts();
      this.error.set(
        error instanceof Error ? error.message : 'Unable to connect to the API.'
      );
    } finally {
      this.loading.set(false);
    }
  }

  protected async refresh(): Promise<void> {
    if (this.loading()) return;

    this.loading.set(true);
    this.error.set('');

    try {
      await this.loadCharts();
    } catch (error) {
      this.error.set(
        error instanceof Error ? error.message : 'Unable to refresh charts.'
      );
    } finally {
      this.loading.set(false);
    }
  }

  private async loadCharts(): Promise<void> {
    const response = await fetch('/api/Dashboard/charts', {
      headers: {
        Authorization: `Bearer ${this.token}`
      }
    });

    if (response.status === 401) {
      this.logout();
      throw new Error('Session expired. Please sign in again.');
    }

    if (response.status === 403) {
      throw new Error('Dashboard access requires Admin or SafetyManager permissions.');
    }

    if (!response.ok) {
      throw new Error('Unable to load dashboard data.');
    }

    const data: DashboardCharts = await response.json();

    this.totalEvents.set(
      data.eventsByType.reduce((sum, event) => sum + event.count, 0)
    );

    this.missingWeeks.set(
      data.weeklyFleetScores.filter(week => week.averageScore === null).length
    );

    this.renderCharts(data);
  }

  private renderCharts(data: DashboardCharts): void {
    this.destroyCharts();

    this.lineChart = new Chart(this.lineCanvas.nativeElement, {
      type: 'line',
      data: {
        labels: data.weeklyFleetScores.map(week => week.weekStart),
        datasets: [{
          label: 'Fleet Average Score',
          data: data.weeklyFleetScores.map(week => week.averageScore),
          borderColor: '#2563eb',
          backgroundColor: 'rgba(37, 99, 235, 0.10)',
          pointBackgroundColor: '#2563eb',
          pointRadius: 5,
          borderWidth: 3,
          tension: 0.3,
          fill: true,
          spanGaps: false
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false }
        },
        scales: {
          y: {
            min: 0,
            max: 100,
            title: { display: true, text: 'Average Score' }
          }
        }
      }
    });

    this.barChart = new Chart(this.barCanvas.nativeElement, {
      type: 'bar',
      data: {
        labels: data.eventsByType.map(event => this.eventLabel(event.type)),
        datasets: [{
          label: 'Events',
          data: data.eventsByType.map(event => event.count),
          backgroundColor: [
            '#2563eb',
            '#0891b2',
            '#0d9488',
            '#64748b',
            '#6366f1'
          ],
          borderRadius: 6
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false }
        },
        scales: {
          y: {
            beginAtZero: true,
            ticks: { precision: 0 },
            title: { display: true, text: 'Number of Events' }
          }
        }
      }
    });
  }

  private eventLabel(type: string): string {
    const labels: Record<string, string> = {
      Speeding: 'Speeding',
      HarshBraking: 'Harsh Braking',
      HarshAcceleration: 'Harsh Acceleration',
      SharpCornering: 'Sharp Cornering',
      PhoneUsing: 'Phone Using'
    };

    return labels[type] ?? type;
  }

  protected logout(): void {
    this.token = '';
    this.password = '';
    this.authenticated.set(false);
    this.totalEvents.set(0);
    this.missingWeeks.set(0);
    this.error.set('');
    this.destroyCharts();
  }

  private destroyCharts(): void {
    this.lineChart?.destroy();
    this.barChart?.destroy();
    this.lineChart = undefined;
    this.barChart = undefined;
  }

  ngOnDestroy(): void {
    this.destroyCharts();
  }
}