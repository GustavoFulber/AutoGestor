import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="user-list">
      <h2>Lista de Usuários</h2>
      <p>Em desenvolvimento...</p>
    </div>
  `,
  styles: [`
    .user-list {
      padding: 20px;
    }
  `]
})
export class UserListComponent {}
