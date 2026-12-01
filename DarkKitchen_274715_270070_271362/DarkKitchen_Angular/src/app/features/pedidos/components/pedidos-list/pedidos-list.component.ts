import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { PedidoService } from '../../services/pedido.service';
import { AuthService } from '../../../../core/services/auth.service';
import { Pedido, PedidoResumen, ESTADOS_PEDIDO } from '../../models/pedido.model';

@Component({
  selector: 'app-pedidos-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatTableModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule
  ],
  templateUrl: './pedidos-list.component.html'
})
export class PedidosListComponent implements OnInit {
  rol: string = '';
  pedidos: (Pedido | PedidoResumen)[] = [];
  estados = ESTADOS_PEDIDO;
  error = '';

  fechaDesde: string = new Date(Date.now() - 7 * 86400000).toISOString().substring(0, 10);
  fechaHasta: string = new Date().toISOString().substring(0, 10);
  estadoFiltro: string = '';
  direccionFiltro: string = '';

  columnasCliente = ['id', 'fecha', 'estado', 'montoTotal', 'acciones'];
  columnasPreparador = ['id', 'fecha', 'estado', 'direccion', 'montoTotal', 'acciones'];
  columnasAdmin = ['id', 'fecha', 'estado', 'direccion', 'montoTotal', 'acciones'];

private estadoMap: { [key: number]: string } = {
  0: 'Pendiente',
  1: 'Preparado',
  2: 'Cancelado',
  3: 'EnCamino',
  4: 'Entregado',
  5: 'NoEntregado',
  6: 'Demorado'
};

  get columnas(): string[] {
    if (this.rol === 'Cliente') return this.columnasCliente;
    if (this.rol === 'Preparador') return this.columnasPreparador;
    return this.columnasAdmin;
  }

  constructor(
    private pedidoService: PedidoService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.rol = this.authService.getRol() ?? '';
    this.cargar();
  }

  private mapearEstados(pedidos: any[]): any[] {
    return pedidos.map(p => ({
      ...p,
      estado: this.estadoMap[p.estado as any] ?? p.estado
    }));
  }

  cargar(): void {
    const desde = `${this.fechaDesde}T00:00:00`;
    const hasta = `${this.fechaHasta}T23:59:59`;

    if (this.rol === 'Cliente') {
      const clienteId = localStorage.getItem('usuarioId') ?? '';
      this.pedidoService.getMisPedidos(clienteId, desde, hasta, this.estadoFiltro || undefined)
        .subscribe({
          next: (p) => this.pedidos = this.mapearEstados(p),
          error: () => this.error = 'Error al cargar pedidos'
        });
    } else {
      this.pedidoService.getPedidosByEstado(desde, hasta, this.estadoFiltro || undefined, this.direccionFiltro || undefined)
        .subscribe({
          next: (p) => this.pedidos = this.mapearEstados(p),
          error: () => this.error = 'Error al cargar pedidos'
        });
    }
  }

  verDetalle(id: string): void {
    this.router.navigate(['/pedidos', id]);
  }

  nuevoPedido(): void {
    this.router.navigate(['/pedidos/nuevo']);
  }
}
