import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div class="layout">
      <nav>
        <h1>Inventory Management</h1>
        <a routerLink="/products" routerLinkActive="active">Products</a>
        <a routerLink="/categories" routerLinkActive="active">Categories</a>
      </nav>
      <main>
        <router-outlet />
      </main>
    </div>
  `,
  styles: [
    `
      .layout {
        max-width: 1100px;
        margin: 0 auto;
        padding: 1rem;
        font-family: system-ui, sans-serif;
      }
      nav {
        display: flex;
        align-items: center;
        gap: 1rem;
        margin-bottom: 1.5rem;
        padding-bottom: 0.75rem;
        border-bottom: 1px solid #ddd;
      }
      nav h1 {
        font-size: 1.25rem;
        margin: 0;
        margin-right: auto;
      }
      a {
        text-decoration: none;
        color: #333;
        padding: 0.25rem 0.5rem;
      }
      a.active {
        font-weight: 600;
        border-bottom: 2px solid #1976d2;
      }
    `
  ]
})
export class AppComponent {}
