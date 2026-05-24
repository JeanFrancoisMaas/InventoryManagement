import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AsyncPipe } from '@angular/common';
import { BehaviorSubject, catchError, of, switchMap } from 'rxjs';
import { CategoryService } from '../../services/category.service';
import { Category, CategoryTreeNode } from '../../models/category.model';
import { CategoryTreeNodeComponent } from '../../components/category-tree-node/category-tree-node.component';

@Component({
  selector: 'app-categories-page',
  standalone: true,
  imports: [ReactiveFormsModule, AsyncPipe, CategoryTreeNodeComponent],
  template: `
    <section class="page">
      <h2>Categories</h2>

      @if (errorMessage) {
        <div class="alert error">{{ errorMessage }}</div>
      }
      @if (successMessage) {
        <div class="alert success">{{ successMessage }}</div>
      }

      <form [formGroup]="form" (ngSubmit)="createCategory()" class="category-form">
        <h3>Add Category</h3>
        <label>
          Name *
          <input formControlName="name" />
        </label>
        <label>
          Description
          <input formControlName="description" />
        </label>
        <label>
          Parent Category
          <select formControlName="parentCategoryId">
            <option value="">None (root)</option>
            @for (cat of (flatCategories$ | async) ?? []; track cat.id) {
              <option [value]="cat.id">{{ cat.name }}</option>
            }
          </select>
        </label>
        <button type="submit" [disabled]="form.invalid || saving">
          {{ saving ? 'Saving...' : 'Create Category' }}
        </button>
      </form>

      <div class="lists">
        <div>
          <h3>Flat List</h3>
          <ul>
            @for (cat of (flatCategories$ | async) ?? []; track cat.id) {
              <li>{{ cat.name }} @if (cat.parentCategoryId) { (child) }</li>
            }
          </ul>
        </div>
        <div>
          <h3>Category Tree</h3>
          <ul class="tree">
            @for (node of (tree$ | async) ?? []; track node.id) {
              <app-category-tree-node [node]="node" />
            }
          </ul>
        </div>
      </div>
    </section>
  `,
  styles: [
    `
      .page {
        display: flex;
        flex-direction: column;
        gap: 1rem;
      }
      .category-form {
        display: flex;
        flex-direction: column;
        gap: 0.5rem;
        max-width: 75%;
        padding: 1rem;
        border: 1px solid #ddd;
      }
      .lists {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 2rem;
      }
      .tree {
        list-style: none;
        padding-left: 0;
      }
      .tree ul {
        margin-left: 1.25rem;
      }
      .alert.error {
        background: #fdecea;
        color: #b00020;
        padding: 0.5rem;
      }
      .alert.success {
        background: #e8f5e9;
        padding: 0.5rem;
      }
    `
  ]
})
export class CategoriesPageComponent {
  private readonly categoryService = inject(CategoryService);
  private readonly fb = inject(FormBuilder);

  private readonly refresh$ = new BehaviorSubject<void>(undefined);

  readonly flatCategories$ = this.refresh$.pipe(
    switchMap(() =>
      this.categoryService.getCategories().pipe(catchError(() => of([] as Category[])))
    )
  );

  readonly tree$ = this.refresh$.pipe(
    switchMap(() =>
      this.categoryService.getCategoryTree().pipe(catchError(() => of([] as CategoryTreeNode[])))
    )
  );

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    description: [''],
    parentCategoryId: ['']
  });

  saving = false;
  errorMessage: string | null = null;
  successMessage: string | null = null;

  createCategory(): void {
    if (this.form.invalid) {
      return;
    }

    const raw = this.form.getRawValue();
    this.saving = true;
    this.categoryService
      .createCategory({
        name: raw.name,
        description: raw.description,
        parentCategoryId: raw.parentCategoryId || null
      })
      .subscribe({
        next: () => {
          this.saving = false;
          this.successMessage = 'Category created.';
          this.form.reset({ name: '', description: '', parentCategoryId: '' });
          this.refresh$.next();
          setTimeout(() => (this.successMessage = null), 3000);
        },
        error: (err) => {
          this.saving = false;
          this.errorMessage = err?.error?.error ?? 'Failed to create category.';
        }
      });
  }
}
