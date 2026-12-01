import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, MatButtonModule, MatCardModule],
  templateUrl: './home.component.html'
})
export class HomeComponent implements OnInit {
  rol: string = '';
  seccionesDisponibles: { label: string; ruta: string }[] = [];

  constructor(private authService: AuthService, private router: Router) {}

  ngOnInit(): void {
    this.rol = this.authService.getRol() ?? '';
    this.seccionesDisponibles = this.calcularSecciones();
  }

  private calcularSecciones(): { label: string; ruta: string }[] {
    const secciones = [];

    if (this.rol === 'Cliente') {
      secciones.push({ label: 'Mis pedidos', ruta: '/pedidos' });
      secciones.push({ label: 'Productos', ruta: '/productos' });
    }

    if (this.rol === 'Preparador') {
      secciones.push({ label: 'Pedidos', ruta: '/pedidos' });
    }

    if (this.rol === 'Administrativo') {
      secciones.push({ label: 'Productos', ruta: '/productos' });
      secciones.push({ label: 'Promociones', ruta: '/promociones' });
      secciones.push({ label: 'Pedidos', ruta: '/pedidos' });
      secciones.push({ label: 'Usuarios', ruta: '/usuarios' });
      secciones.push({ label: 'Tipo Entrega', ruta: '/tipos-entrega' });
    }

    return secciones;
  }

  irA(ruta: string): void {
    this.router.navigate([ruta]);
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
