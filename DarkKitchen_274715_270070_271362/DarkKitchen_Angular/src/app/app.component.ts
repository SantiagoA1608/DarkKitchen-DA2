import { Component } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from './shared/components/navbar/navbar.component';
import { AuthService } from './core/services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, CommonModule, NavbarComponent],
  template: `
    @if (authService.isLoggedIn() && !isLoginPage()) {
      <app-navbar />
    }
    <router-outlet />
  `
})
export class AppComponent {
  constructor(public authService: AuthService, private router: Router) {}

  isLoginPage(): boolean {
    return this.router.url === '/login';
  }
}