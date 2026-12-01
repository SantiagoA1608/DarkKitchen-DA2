import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';
import { FormsModule } from '@angular/forms';
import { ProductoService } from '../../services/producto.service';
import { Producto } from '../../models/producto.model';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-productos-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    MatTooltipModule
  ],
  templateUrl: './productos-list.component.html',
  styleUrl: './productos-list.component.css'
})
export class ProductosListComponent implements OnInit {
  productos: Producto[] = [];
  
  // Filters
  filtroNombre: string = '';
  filtroLinea: string = '';
  filtroCategoria: string = ''; // '' means 'Todas', '0' for Pastas, '1' for Parrilla
  filtroActivo: string = 'todos'; // 'todos', 'activos', 'inactivos' (only relevant/visible for Administrativo)

  esAdmin: boolean = false;
  columnas: string[] = [];

  constructor(
    private productoService: ProductoService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.esAdmin = this.authService.getRol() === 'Administrativo';
    
    // Set columns depending on role
    if (this.esAdmin) {
      this.columnas = ['codigo', 'nombre', 'precio', 'lineaProducto', 'categoria', 'imagenes', 'estado', 'acciones'];
    } else {
      this.columnas = ['codigo', 'nombre', 'precio', 'lineaProducto', 'categoria', 'imagenes'];
    }
    
    this.cargarProductos();
  }

  cargarProductos(): void {
    const filtros: any = {};

    if (this.filtroNombre.trim()) {
      filtros.nombre = this.filtroNombre.trim();
    }

    if (this.filtroLinea.trim()) {
      filtros.lineaProducto = this.filtroLinea.trim();
    }

    if (this.filtroCategoria !== '') {
      filtros.categoria = this.filtroCategoria;
    }

    // Role recommendations logic:
    // If the logged in user is a Client, the frontend must automatically send active=true in URL parameters.
    // Administrators must be able to query both states.
    if (this.esAdmin) {
      if (this.filtroActivo === 'activos') {
        filtros.activo = true;
      } else if (this.filtroActivo === 'inactivos') {
        filtros.activo = false;
      }
      // 'todos' means filtros.activo is left undefined, which retrieves both active and inactive
    } else {
      filtros.activo = true;
    }

    this.productoService.getAll(filtros).subscribe({
      next: (data) => this.productos = data,
      error: (err) => {
        console.error('Error al cargar productos:', err);
        this.productos = [];
      }
    });
  }

  getCategoriaLabel(categoria: any): string {
    // Handle numeric or string representations from the backend
    if (categoria === 0 || categoria === '0' || categoria === 'Pastas') {
      return 'Pastas';
    }
    if (categoria === 1 || categoria === '1' || categoria === 'Parrilla') {
      return 'Parrilla';
    }
    return categoria || '-';
  }

  nuevo(): void {
    this.router.navigate(['/productos/nuevo']);
  }

  importar(): void {
    this.router.navigate(['/productos/importar']);
  }

  editar(id: string): void {
    this.router.navigate(['/productos/editar', id]);
  }
}
