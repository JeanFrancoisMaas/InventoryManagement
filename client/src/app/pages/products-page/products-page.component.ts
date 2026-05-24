import { Component, inject } from '@angular/core';
import { BehaviorSubject, catchError, combineLatest, map, of, startWith, switchMap } from 'rxjs';
import { AsyncPipe } from '@angular/common';
import { ProductService } from '../../services/product.service';
import { CategoryService } from '../../services/category.service';
import { Product, CreateProductRequest, UpdateProductRequest, PagedProductResponse } from '../../models/product.model';
import { Category } from '../../models/category.model';
import { SearchBarComponent } from '../../components/search-bar/search-bar.component';
import { CategoryFilterComponent } from '../../components/category-filter/category-filter.component';
import { ProductListComponent } from '../../components/product-list/product-list.component';
import { ProductFormComponent } from '../../components/product-form/product-form.component';

interface ProductsViewState {
  loading: boolean;
  error: string | null;
  data: PagedProductResponse | null;
}

@Component({
  selector: 'app-products-page',
  standalone: true,
  imports: [
    AsyncPipe,
    SearchBarComponent,
    CategoryFilterComponent,
    ProductListComponent,
    ProductFormComponent
  ],
  template: `
    <section class="page">
      <header>
        <h2>Products</h2>
        <button type="button" (click)="startAdd()">Add Product</button>
      </header>

      <div class="filters">
        <app-search-bar [value]="searchTerm" (search)="onSearch($event)" />
        <app-category-filter
          [categories]="(categories$ | async) ?? []"
          [selectedCategoryId]="selectedCategoryId"
          (categoryChange)="onCategoryChange($event)"
        />
      </div>

      @if (errorMessage) {
        <div class="alert error" role="alert">{{ errorMessage }}</div>
      }
      @if (successMessage) {
        <div class="alert success" role="status">{{ successMessage }}</div>
      }

      @if (showForm) {
        <app-product-form
          [product]="editingProduct"
          [categories]="(categories$ | async) ?? []"
          [saving]="saving"
          (save)="onSave($event)"
          (cancelled)="cancelForm()"
        />
      }

      @if ((state$ | async)?.loading) {
        <p class="loading">Loading products...</p>
      } @else {
        <app-product-list
          [products]="(state$ | async)?.data?.items ?? []"
          (edit)="startEdit($event)"
          (delete)="confirmDelete($event)"
        />

        @if ((state$ | async)?.data; as data) {
          <div class="pagination">
            <button type="button" [disabled]="page <= 1" (click)="changePage(page - 1)">Previous</button>
            <span>Page {{ data.page }} of {{ data.totalPages || 1 }} ({{ data.totalCount }} items)</span>
            <button
              type="button"
              [disabled]="page >= data.totalPages"
              (click)="changePage(page + 1)"
            >
              Next
            </button>
          </div>
        }
      }
    </section>
  `,
  styles: [
    `
      .page {
        display: flex;
        flex-direction: column;
        gap: 1rem;
      }
      header {
        display: flex;
        justify-content: space-between;
        align-items: center;
      }
      .filters {
        display: flex;
        flex-wrap: wrap;
        gap: 1rem;
        align-items: flex-end;
      }
      .alert {
        padding: 0.75rem;
        border-radius: 4px;
      }
      .alert.error {
        background: #fdecea;
        color: #b00020;
      }
      .alert.success {
        background: #e8f5e9;
        color: #1b5e20;
      }
      .loading {
        color: #666;
      }
      .pagination {
        display: flex;
        gap: 1rem;
        align-items: center;
      }
    `
  ]
})
export class ProductsPageComponent {
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);

  readonly categories$ = this.categoryService.getCategories().pipe(
    catchError(() => of([] as Category[]))
  );

  private readonly refresh$ = new BehaviorSubject<void>(undefined);
  private readonly query$ = new BehaviorSubject({
    page: 1,
    pageSize: 10,
    search: '',
    categoryId: null as string | null
  });

  searchTerm = '';
  selectedCategoryId: string | null = null;
  page = 1;
  showForm = false;
  editingProduct: Product | null = null;
  saving = false;
  errorMessage: string | null = null;
  successMessage: string | null = null;

  readonly state$ = combineLatest([this.refresh$, this.query$]).pipe(
    switchMap(([, query]) =>
      this.productService
        .getProducts({
          page: query.page,
          pageSize: query.pageSize,
          search: query.search || null,
          categoryId: query.categoryId
        })
        .pipe(
          map(
            (data): ProductsViewState => ({
              loading: false,
              error: null,
              data
            })
          ),
          catchError((err) =>
            of({
              loading: false,
              error: err?.error?.error ?? 'Failed to load products.',
              data: null
            } as ProductsViewState)
          ),
          startWith({ loading: true, error: null, data: null } as ProductsViewState)
        )
    )
  );

  onSearch(term: string): void {
    this.searchTerm = term;
    this.page = 1;
    this.query$.next({
      ...this.query$.value,
      page: 1,
      search: term
    });
  }

  onCategoryChange(categoryId: string | null): void {
    this.selectedCategoryId = categoryId;
    this.page = 1;
    this.query$.next({
      ...this.query$.value,
      page: 1,
      categoryId
    });
  }

  changePage(page: number): void {
    this.page = page;
    this.query$.next({ ...this.query$.value, page });
  }

  startAdd(): void {
    this.editingProduct = null;
    this.showForm = true;
  }

  startEdit(product: Product): void {
    this.editingProduct = product;
    this.showForm = true;
  }

  cancelForm(): void {
    this.showForm = false;
    this.editingProduct = null;
  }

  onSave(payload: CreateProductRequest | UpdateProductRequest): void {
    this.saving = true;
    this.errorMessage = null;

    const request$ = this.editingProduct
      ? this.productService.updateProduct(this.editingProduct.id, payload)
      : this.productService.createProduct(payload);

    request$.subscribe({
      next: () => {
        this.saving = false;
        this.successMessage = this.editingProduct ? 'Product updated.' : 'Product created.';
        this.cancelForm();
        this.refresh$.next();
        setTimeout(() => (this.successMessage = null), 3000);
      },
      error: (err) => {
        this.saving = false;
        this.errorMessage = err?.error?.error ?? 'Failed to save product.';
      }
    });
  }

  confirmDelete(product: Product): void {
    if (!confirm(`Delete "${product.name}"? This cannot be undone.`)) {
      return;
    }

    this.productService.deleteProduct(product.id).subscribe({
      next: () => {
        this.successMessage = 'Product deleted.';
        this.refresh$.next();
        setTimeout(() => (this.successMessage = null), 3000);
      },
      error: (err) => {
        this.errorMessage = err?.error?.error ?? 'Failed to delete product.';
      }
    });
  }
}
