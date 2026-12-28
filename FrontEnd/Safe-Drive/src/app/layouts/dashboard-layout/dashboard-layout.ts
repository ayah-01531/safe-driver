import { DOCUMENT } from '@angular/common';
import { Component, Injector, OnDestroy, OnInit, afterNextRender, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ThemeStylesService } from '../../Core/Services/style.service';
import { Sidebar } from './sidebar/sidebar';
import { Navbar } from './navbar/navbar';
import { DashboardFooter } from './dashboard-footer/dashboard-footer';

@Component({
  selector: 'app-dashboard-layout',
  imports: [RouterOutlet,Sidebar,Navbar,DashboardFooter],
  templateUrl: './dashboard-layout.html',
})
export class DashboardLayout implements OnInit, OnDestroy {
  private body = inject(DOCUMENT).body;
  private theme = inject(ThemeStylesService);
  ready = signal(false);
  private injector = inject(Injector);

  async ngOnInit() {
    await this.theme.load('dashboard', ['/themes/admin/css/app.css']);

    this.ready.set(true);
afterNextRender(() => this.loadScript('/themes/admin/css/app.js', true), {
    injector: this.injector,
  });
  }
private loadScript(src: string, isModule = false): Promise<void> {
  return new Promise((resolve, reject) => {
    if (document.querySelector(`script[src="${src}"]`)) return resolve();

    const script = document.createElement('script');
    script.src = src;
    if (isModule) script.type = 'module';
    script.onload = () => resolve();
    script.onerror = () => reject(new Error(`Failed to load ${src}`));
    document.body.appendChild(script);
  });}

  ngOnDestroy() {
    this.theme.unload('dashboard');
  }
}