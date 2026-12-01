import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { PromocionService } from '../../services/promocion.service';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-promociones-list',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatButtonModule, MatIconModule],
  templateUrl: './promociones-list.component.html',
  styleUrl: './promociones-list.component.css'
})
export class PromocionesListComponent implements OnInit {
  promociones: any[] = [];
  error: string = '';
  displayedColumns = ['nombre', 'fechaDesde', 'fechaHasta', 'porcentajeDescuento', 'acciones'];

  constructor(
    private promocionService: PromocionService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.cargarPromociones();
  }

  cargarPromociones(): void {
    this.promocionService.getAll().subscribe({
      next: (data) => this.promociones = data,
      error: (err) => this.error = err.error?.mensaje || 'Error al cargar promociones'
    });
  }

  irACrear(): void {
    this.router.navigate(['/promociones/nueva']);
  }

  irAEditar(id: string): void {
    this.router.navigate(['/promociones/editar', id]);
  }

  irAProductos(id: string): void {
    this.router.navigate(['/promociones', id, 'productos']);
  }

  esAdmin(): boolean {
    return this.authService.getRol() === 'Administrativo';
  }
}