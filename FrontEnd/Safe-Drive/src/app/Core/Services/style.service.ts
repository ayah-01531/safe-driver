
import { DOCUMENT } from '@angular/common';
import { Injectable, Service, inject } from '@angular/core';

@Service()
export class ThemeStylesService {
  private doc = inject(DOCUMENT);
  private links: Record<string, HTMLLinkElement[]> = {};

  load(key: string, urls: string[]): Promise<unknown> {
    this.unload(key);

    const loaded = urls.map(href => new Promise(resolve => {
      const link = this.doc.createElement('link');
      link.rel = 'stylesheet';
      link.href = href;
      link.onload = resolve;
      link.onerror = resolve;
      this.doc.head.appendChild(link);
      (this.links[key] ??= []).push(link);
    }));

    return Promise.all(loaded);
  }

  unload(key: string): void {
    this.links[key]?.forEach(link => link.remove());
    delete this.links[key];
  }
}