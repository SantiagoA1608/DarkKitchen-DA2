import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { PromocionService } from '../../services/promocion.service';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AuthService } from '../../../../core/services/auth.service';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-promocion-productos',
  standalone: true,
  imports: [CommonModule, FormsModule, MatTableModule, MatButtonModule, MatIconModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatCardModule],
  templateUrl: './promocion-productos.component.html',
  styleUrl: './promocion-productos.component.css'
})
export class PromocionProductosComponent implements OnInit {
  promocionId: string = '';
  promocion: any = null;
  todosLosProductos: any[] = [];
  productosFiltrados: any[] = [];
  productoIdSeleccionado: string = '';
  filtroCodigo: string = '';
  filtroNombre: string = '';
  filtroCategoria: string = '';
  categorias: string[] = ['Pastas', 'Parrilla'];
  error: string = '';
  displayedColumns = ['nombre', 'codigo', 'acciones'];
  displayedColumnsBusqueda = ['nombre', 'codigo', 'categoria', 'seleccionar'];

  constructor(
    private promocionService: PromocionService,
    private authService: AuthService,
    private http: HttpClient,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.promocionId = this.route.snapshot.paramMap.get('id') || '';
    this.cargarPromocion();
    this.cargarProductosDisponibles();
  }

  cargarPromocion(): void {
    this.promocionService.getAll().subscribe({
      next: (data) => {
        this.promocion = data.find(p => p.id === this.promocionId);
      },
      error: (err) => this.error = err.error?.mensaje || 'Error al cargar la promoción'
    });
  }

private categoriaMap: { [key: number]: string } = {
  0: 'Pastas',
  1: 'Parrilla'
};

cargarProductosDisponibles(): void {
  const headers = new HttpHeaders({ Authorization: this.authService.getToken() || '' });
  this.http.get<any[]>('http://localhost:5000/api/productos', { headers }).subscribe({
    next: (data) => {
      this.todosLosProductos = data.map(p => ({
        ...p,
        categoria: this.categoriaMap[p.categoria] ?? p.categoria
      }));
      this.productosFiltrados = [...this.todosLosProductos];
    },
    error: () => this.error = 'Error al cargar productos'
  });
}

  filtrar(): void {
    this.productosFiltrados = this.todosLosProductos.filter(p => {
      const matchCodigo = !this.filtroCodigo || p.codigo?.toLowerCase().includes(this.filtroCodigo.toLowerCase());
      const matchNombre = !this.filtroNombre || p.nombre?.toLowerCase().includes(this.filtroNombre.toLowerCase());
      const matchCategoria = !this.filtroCategoria || p.categoria === this.filtroCategoria;
      return matchCodigo && matchNombre && matchCategoria;
    });
  }

  limpiarFiltros(): void {
    this.filtroCodigo = '';
    this.filtroNombre = '';
    this.filtroCategoria = '';
    this.productosFiltrados = this.todosLosProductos;
  }

  asociar(productoId: string): void {
    this.promocionService.asociarProducto(this.promocionId, productoId).subscribe({
      next: () => this.cargarPromocion(),
      error: (err) => this.error = err.error?.mensaje || 'Error al asociar producto'
    });
  }

  desasociar(productoId: string): void {
    this.promocionService.desasociarProducto(this.promocionId, productoId).subscribe({
      next: () => this.cargarPromocion(),
      error: (err) => this.error = err.error?.mensaje || 'Error al desasociar producto'
    });
  }

  volver(): void {
    this.router.navigate(['/promociones']);
  }
}