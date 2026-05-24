import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Category } from '../../models/category.model';

@Component({
  selector: 'app-category-filter',
  standalone: true,
  template: `
    <label class="category-filter">
      Category
      <select [value]="selectedCategoryId ?? ''" (change)="onChange($event)">
        <option value="">All categories</option>
        @for (category of categories; track category.id) {
          <option [value]="category.id">{{ category.name }}</option>
        }
      </select>
    </label>
  `,
  styles: [
    `
      .category-filter {
        display: flex;
        flex-direction: column;
        gap: 0.25rem;
        font-size: 0.875rem;
      }
      select {
        padding: 0.5rem;
        min-width: 200px;
      }
    `
  ]
})
export class CategoryFilterComponent {
  @Input() categories: Category[] = [];
  @Input() selectedCategoryId: string | null = null;
  @Output() categoryChange = new EventEmitter<string | null>();

  onChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.categoryChange.emit(value || null);
  }
}
