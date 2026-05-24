import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Category } from '../../models/category.model';
import { CreateProductRequest, Product, UpdateProductRequest } from '../../models/product.model';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <form [formGroup]="form" (ngSubmit)="submit()" class="product-form">
      <h3>{{ product ? 'Edit Product' : 'Add Product' }}</h3>

      <label>
        Name *
        <input formControlName="name" />
        @if (form.controls.name.touched && form.controls.name.invalid) {
          <span class="error">Name is required (max 200 chars).</span>
        }
      </label>

      <label>
        Description
        <textarea formControlName="description" rows="3"></textarea>
      </label>

      <label>
        SKU *
        <input formControlName="sku" />
        @if (form.controls.sku.touched && form.controls.sku.invalid) {
          <span class="error">SKU is required.</span>
        }
      </label>

      <label>
        Price *
        <input type="number" formControlName="price" step="0.01" min="0" />
      </label>

      <label>
        Quantity *
        <input type="number" formControlName="quantity" min="0" />
      </label>

      <label>
        Category *
        <select formControlName="categoryId">
          <option value="">Select category</option>
          @for (category of categories; track category.id) {
            <option [value]="category.id">{{ category.name }}</option>
          }
        </select>
        @if (form.controls.categoryId.touched && form.controls.categoryId.invalid) {
          <span class="error">Category is required.</span>
        }
      </label>

      <div class="actions">
        <button type="submit" [disabled]="form.invalid || saving">{{ saving ? 'Saving...' : 'Save' }}</button>
        <button type="button" class="secondary" (click)="cancelled.emit()">Cancel</button>
      </div>
    </form>
  `,
  styles: [
    `
      .product-form {
        display: flex;
        flex-direction: column;
        gap: 0.75rem;
        max-width: 480px;
        padding: 1rem;
        border: 1px solid #ddd;
        border-radius: 4px;
        background: #fafafa;
      }
      label {
        display: flex;
        flex-direction: column;
        gap: 0.25rem;
        font-size: 0.875rem;
      }
      input,
      textarea,
      select {
        padding: 0.5rem;
      }
      .error {
        color: #b00020;
        font-size: 0.75rem;
      }
      .actions {
        display: flex;
        gap: 0.5rem;
      }
      .secondary {
        background: #eee;
      }
    `
  ]
})
export class ProductFormComponent implements OnChanges {
  private readonly fb = inject(FormBuilder);

  @Input() product: Product | null = null;
  @Input() categories: Category[] = [];
  @Input() saving = false;
  @Output() save = new EventEmitter<CreateProductRequest | UpdateProductRequest>();
  @Output() cancelled = new EventEmitter<void>();

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    description: [''],
    sku: ['', Validators.required],
    price: [0, [Validators.required, Validators.min(0)]],
    quantity: [0, [Validators.required, Validators.min(0)]],
    categoryId: ['', Validators.required]
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['product']) {
      if (this.product) {
        this.form.patchValue({
          name: this.product.name,
          description: this.product.description,
          sku: this.product.sku,
          price: this.product.price,
          quantity: this.product.quantity,
          categoryId: this.product.categoryId
        });
      } else {
        this.form.reset({
          name: '',
          description: '',
          sku: '',
          price: 0,
          quantity: 0,
          categoryId: ''
        });
      }
    }
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.save.emit(this.form.getRawValue());
  }
}
