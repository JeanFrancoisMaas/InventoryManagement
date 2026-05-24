import { Component, Input } from '@angular/core';
import { CategoryTreeNode } from '../../models/category.model';

@Component({
  selector: 'app-category-tree-node',
  standalone: true,
  imports: [CategoryTreeNodeComponent],
  template: `
    <li>
      <span>{{ node.name }}</span>
      @if (node.children.length > 0) {
        <ul>
          @for (child of node.children; track child.id) {
            <app-category-tree-node [node]="child" />
          }
        </ul>
      }
    </li>
  `
})
export class CategoryTreeNodeComponent {
  @Input({ required: true }) node!: CategoryTreeNode;
}
