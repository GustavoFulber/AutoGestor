import { Component, signal } from '@angular/core';
import { RouterOutlet, RouterModule, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from './components/navbar/navbar.component';
import { CookieBannerComponent } from './shared/cookie-banner/cookie-banner.component';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterModule, NavbarComponent, CommonModule, CookieBannerComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('AutoGestor Oficinas');

  constructor(public router: Router) {}

  get isHomePage(): boolean {
    const url = this.router.url.split('?')[0];
    return url === '/' || url === '/lgpd/solicitacao'
        || url === '/login' || url === '/recuperar-senha' || url === '/redefinir-senha'
        || url === '/ajuda';
  }
}
