import { Component, OnDestroy, OnInit, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { PublicHeader } from './public-header/public-header';
import { PublicFooter } from './public-footer/public-footer';
import { ThemeStylesService } from '../../Core/Services/style.service';

@Component({
  selector: 'app-public-layout',
  imports: [RouterOutlet, PublicHeader, PublicFooter],
  templateUrl: './public-layout.html',
})
export class PublicLayout implements OnInit, OnDestroy {
  private theme = inject(ThemeStylesService);
  private platformId = inject(PLATFORM_ID);

  async ngOnInit() {
    if (isPlatformBrowser(this.platformId)) {
      await this.theme.load('public', ['/themes/abacus/css/style.css']);
    }
  }

  ngOnDestroy() {
    if (isPlatformBrowser(this.platformId)) {
      this.theme.unload('public');
    }
  }
}