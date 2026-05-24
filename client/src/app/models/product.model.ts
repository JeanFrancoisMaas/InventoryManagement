export interface Product {
  id: string;
  name: string;
  description: string;
  sku: string;
  price: number;
  quantity: number;
  categoryId: string;
  categoryName?: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface CreateProductRequest {
  name: string;
  description: string;
  sku: string;
  price: number;
  quantity: number;
  categoryId: string;
}

export interface UpdateProductRequest extends CreateProductRequest {}

export interface PagedProductResponse {
  items: Product[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface ProductListQuery {
  page?: number;
  pageSize?: number;
  categoryId?: string | null;
  search?: string | null;
  sortBy?: string | null;
  sortDescending?: boolean;
}
