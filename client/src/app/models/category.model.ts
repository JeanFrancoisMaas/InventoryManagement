export interface Category {
  id: string;
  name: string;
  description: string;
  parentCategoryId?: string | null;
}

export interface CategoryTreeNode extends Category {
  children: CategoryTreeNode[];
}

export interface CreateCategoryRequest {
  name: string;
  description: string;
  parentCategoryId?: string | null;
}
