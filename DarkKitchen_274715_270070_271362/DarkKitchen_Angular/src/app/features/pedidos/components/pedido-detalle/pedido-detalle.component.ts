import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { PedidoService } from '../../services/pedido.service';
import { AuthService } from '../../../../core/services/auth.service';
import { Pedido } from '../../models/pedido.model';

@Component({
  selector: 'app-pedido-detalle',
  standalone: true,
  imports: [CommonModule, MatButtonModule, MatTableModule],
  templateUrl: './pedido-detalle.component.html'
})
export class PedidoDetalleComponent implements OnInit {
  pedido?: Pedido;
  rol: string = '';
  error = '';
  columnasItems = ['nombre', 'precio', 'cantidad', 'subtotal'];

private estadoMap: { [key: number]: string } = {
  0: 'Pendiente',
  1: 'Preparado',
  2: 'Cancelado',
  3: 'EnCamino',
  4: 'Entregado',
  5: 'NoEntregado',
  6: 'Demorado'
};

  constructor(
    private pedidoService: PedidoService,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.rol = this.authService.getRol() ?? '';
    const id = this.route.snapshot.paramMap.get('id') ?? '';
    this.pedidoService.getById(id).subscribe({
      next: (p) => {
        this.pedido = {
          ...p,
          estado: this.estadoMap[p.estado as any] ?? p.estado
        };
      },
      error: () => this.error = 'Error al cargar el pedido'
    });
  }

  private recargar(): void {
    const id = this.pedido?.id ?? '';
    this.pedidoService.getById(id).subscribe({
      next: (p) => {
        this.pedido = {
          ...p,
          estado: this.estadoMap[p.estado as any] ?? p.estado
        };
      }
    });
  }

  marcarPreparado(): void {
    this.pedidoService.marcarPreparado(this.pedido!.id).subscribe({ next: () => this.recargar() });
  }

  marcarEnCamino(): void {
    this.pedidoService.marcarEnCamino(this.pedido!.id).subscribe({ next: () => this.recargar() });
  }

  entregar(): void {
    this.pedidoService.entregar(this.pedido!.id).subscribe({ next: () => this.recargar() });
  }

  marcarNoEntregado(): void {
    this.pedidoService.marcarNoEntregado(this.pedido!.id).subscribe({ next: () => this.recargar() });
  }

  cancelar(): void {
    this.pedidoService.cancelar(this.pedido!.id).subscribe({ next: () => this.recargar() });
  }

  volver(): void {
    this.router.navigate(['/pedidos']);
  }

  marcarDemorado(): void {
    this.pedidoService.marcarDemorado(this.pedido!.id).subscribe({ next: () => this.recargar() });
  }
}