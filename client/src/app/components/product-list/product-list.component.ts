import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { Product } from '../../models/product.model';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CurrencyPipe, DatePipe],
  template: `
    @if (products.length === 0) {
      <p class="empty">No products found.</p>
    } @else {
      <table>
        <thead>
          <tr>
            <th>Name</th>
            <th>SKU</th>
            <th>Category</th>
            <th>Price</th>
            <th>Qty</th>
            <th>Updated</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          @for (product of products; track product.id) {
            <tr>
              <td>{{ product.name }}</td>
              <td>{{ product.sku }}</td>
              <td>{{ product.categoryName ?? '—' }}</td>
              <td>{{ product.price | currency }}</td>
              <td>{{ product.quantity }}</td>
              <td>{{ product.updatedAt | date: 'short' }}</td>
              <td class="actions">
                <button type="button" (click)="edit.emit(product)">Edit</button>
                <button type="button" class="danger" (click)="delete.emit(product)">Delete</button>
              </td>
            </tr>
          }
        </tbody>
      </table>
    }
  `,
  styles: [
    `
      table {
        width: 100%;
        border-collapse: collapse;
      }
      th,
      td {
        border-bottom: 1px solid #ddd;
        padding: 0.5rem;
        text-align: left;
      }
      .actions {
        display: flex;
        gap: 0.25rem;
      }
      .danger {
        background-color: #b00020;
        color: #fff;
      }
      .empty {
        color: #666;
        font-style: italic;
      }
    `
  ]
})
export class ProductListComponent {
  @Input() products: Product[] = [];
  @Output() edit = new EventEmitter<Product>();
  @Output() delete = new EventEmitter<Product>();
}
