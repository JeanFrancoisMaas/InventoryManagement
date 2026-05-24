import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-search-bar',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="search-bar">
      <input
        type="search"
        [placeholder]="placeholder"
        [(ngModel)]="value"
        (keyup.enter)="onSearch()"
        aria-label="Search products"
      />
      <button type="button" (click)="onSearch()">Search</button>
      @if (value) {
        <button type="button" class="secondary" (click)="clear()">Clear</button>
      }
    </div>
  `,
  styles: [
    `
      .search-bar {
        display: flex;
        gap: 0.5rem;
        align-items: center;
      }
      input {
        flex: 1;
        padding: 0.5rem;
      }
      button {
        padding: 0.5rem 1rem;
      }
      .secondary {
        background: #eee;
      }
    `
  ]
})
export class SearchBarComponent {
  @Input() placeholder = 'Search by name (fuzzy match supported)...';
  @Input() value = '';
  @Output() search = new EventEmitter<string>();

  onSearch(): void {
    this.search.emit(this.value.trim());
  }

  clear(): void {
    this.value = '';
    this.search.emit('');
  }
}
