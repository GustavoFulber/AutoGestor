import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="product-list">
      <h2>Lista de Produtos</h2>
      <p>Em desenvolvimento...</p>
    </div>
  `,
  styles: [`
    .product-list {
      padding: 20px;
    }
  `]
})
export class ProductListComponent {}
