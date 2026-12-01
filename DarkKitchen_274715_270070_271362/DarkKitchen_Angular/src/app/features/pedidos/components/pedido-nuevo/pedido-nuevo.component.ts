import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { PedidoService } from '../../services/pedido.service';
import { PedidoRequest } from '../../models/pedido.model';
import { ProductoService } from '../../../productos/services/producto.service';
import { TipoEntregaService } from '../../../tipos-entrega/services/tipo-entrega.service';
import { PromocionService } from '../../../promociones/services/promocion.service';
import { TipoEntrega } from '../../../tipos-entrega/models/tipo-entrega.model';
import { Producto } from '../../../productos/models/producto.model';

interface ItemCarrito {
  productoId: string;
  nombre: string;
  precio: number;
  cantidad: number;
}

@Component({
  selector: 'app-pedido-nuevo',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatTableModule,
    MatIconModule,
    MatTooltipModule
  ],
  templateUrl: './pedido-nuevo.component.html',
  styleUrl: './pedido-nuevo.component.css'
})
export class PedidoNuevoComponent implements OnInit {
  productos: Producto[] = [];
  tiposEntrega: TipoEntrega[] = [];
  promocionesVigentes: any[] = [];
  carrito: ItemCarrito[] = [];
  columnasCarrito = ['nombre', 'precio', 'cantidad', 'subtotal', 'quitar'];

  productoSeleccionado: Producto | null = null;
  cantidadSeleccionada: number = 1;

  calle: string = '';
  numeroPuerta: string = '';
  apartamento: string = '';

  tipoEntregaSeleccionado: TipoEntrega | null = null;
  error: string = '';

  success: boolean = false;
  pedidoCreado: any = null;

  subtotal: number = 0;
  descuento: number = 0;
  iva: number = 0;
  costoEnvio: number = 0;
  totalCalculado: number = 0;

  get subtotalVal(): number {
    return this.carrito.reduce((sum, i) => sum + i.precio * i.cantidad, 0);
  }

  get descuentoVal(): number {
    let descuentoTotal = 0;

    for (const item of this.carrito) {
      const promosProducto = this.promocionesVigentes.filter(p =>
        p.productos && p.productos.some((prod: any) => prod.id === item.productoId)
      );

      if (promosProducto.length > 0) {
        const mayorDescuento = Math.max(...promosProducto.map(p => p.porcentajeDescuento));
        const precioItem = item.precio * item.cantidad;
        descuentoTotal += Math.floor((precioItem * mayorDescuento) / 100);
      }
    }
    return descuentoTotal;
  }

  filtroCategoriaPedido: string = ''; // '' = todas, '0' Pastas, '1' Parrilla

  get productosFiltrados(): Producto[] {
    if (this.filtroCategoriaPedido === '') return this.productos;
    return this.productos.filter(p =>
      String(p.categoria) === this.filtroCategoriaPedido ||
      p.categoria === Number(this.filtroCategoriaPedido));
  }
  get envioVal(): number {
    return this.tipoEntregaSeleccionado ? this.tipoEntregaSeleccionado.precio : 0;
  }

  get ivaVal(): number {
    const subtotalConDescuento = this.subtotalVal - this.descuentoVal;
    return Math.floor((subtotalConDescuento * 22) / 100);
  }

  get totalVal(): number {
    const subtotalConDescuento = this.subtotalVal - this.descuentoVal;
    return subtotalConDescuento + this.ivaVal + this.envioVal;
  }

  constructor(
    private pedidoService: PedidoService,
    private productoService: ProductoService,
    private tipoEntregaService: TipoEntregaService,
    private promocionService: PromocionService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.productoService.getAll({ activo: true }).subscribe({
      next: (p) => this.productos = p
    });

    this.tipoEntregaService.getAll().subscribe({
      next: (t) => this.tiposEntrega = t
    });

    this.promocionService.getAll().subscribe({
      next: (promos) => {
        const hoy = new Date();
        this.promocionesVigentes = promos.filter(p =>
          new Date(p.fechaDesde) <= hoy && new Date(p.fechaHasta) >= hoy
        );
      },
      error: (err) => console.error('Error al cargar promociones:', err)
    });
  }

  agregarAlCarrito(): void {
    if(!this.productoSeleccionado) {
      this.error = 'Seleccioná un producto.';
      return;
    }
    if(this.cantidadSeleccionada < 1) {
      this.error = 'La cantidad debe ser mayor a 0.';
      return;
    }
    this.error = '';

    const existente = this.carrito.find(i => i.productoId === this.productoSeleccionado!.id);
    if(existente) {
      existente.cantidad += this.cantidadSeleccionada;
    } else {
      this.carrito.push({
        productoId: this.productoSeleccionado.id,
        nombre: this.productoSeleccionado.nombre ?? '',
        precio: this.productoSeleccionado.precio,
        cantidad: this.cantidadSeleccionada
      });
    }
    this.carrito = [...this.carrito];
    this.productoSeleccionado = null;
    this.cantidadSeleccionada = 1;
  }

  incrementarCantidad(item: ItemCarrito): void {
    item.cantidad++;
    this.carrito = [...this.carrito];
  }

  decrementarCantidad(item: ItemCarrito): void {
    if (item.cantidad > 1) {
      item.cantidad--;
      this.carrito = [...this.carrito];
    }
  }

  quitarDelCarrito(productoId: string): void {
    this.carrito = this.carrito.filter(i => i.productoId !== productoId);
  }

  confirmar(): void {
    this.error = '';

    if (this.carrito.length === 0) {
      this.error = 'Debe agregar al menos un producto a su pedido.';
      return;
    }

    if (!this.calle.trim() || !this.numeroPuerta.trim()) {
      this.error = 'La dirección es obligatoria. Complete calle y número.';
      return;          // (el chequeo del apto ya está sacado ✓)
    }
    const direccionConcatenada = this.apartamento.trim()
      ? `${this.calle.trim()} ${this.numeroPuerta.trim()} ${this.apartamento.trim()}`
      : `${this.calle.trim()} ${this.numeroPuerta.trim()}`;   // (concatenación condicional ✓)

    const regexDireccion = /^[A-Za-zÁÉÍÓÚáéíóúñÑ.\s]+ \d+( (\d+|apto\s?\d+))?$/i;
    if (!regexDireccion.test(direccionConcatenada)) {
      this.error = 'La dirección no tiene un formato válido. Ejemplos válidos: "Av. Italia 1234 102" o "Calle Principal 543 apto 201". (No use comas ni guiones)';
      return;
    }

    if (!this.tipoEntregaSeleccionado) {
      this.error = 'Por favor, seleccione un tipo de entrega.';
      return;
    }

    const clienteId = localStorage.getItem('usuarioId') ?? '';

    const body: PedidoRequest = {
      clienteId,
      direccion: direccionConcatenada,
      listaItems: this.carrito.map(i => ({
        productoId: i.productoId,
        cantidad: i.cantidad
      })),
      tipoEntregaId: this.tipoEntregaSeleccionado.id
    };

    this.pedidoService.crear(body).subscribe({
      next: (response) => {
        this.pedidoCreado = response;
        this.subtotal = this.subtotalVal;
        this.descuento = this.descuentoVal;
        this.costoEnvio = this.envioVal;
        this.iva = this.ivaVal;
        this.totalCalculado = this.totalVal;
        this.success = true;
      },
      error: (e) => {
        this.error = e.error?.mensaje || e.error?.message || 'Ocurrió un error inesperado al registrar el pedido.';
        console.error(e);
      }
    });
  }

  cancelar(): void {
    this.router.navigate(['/pedidos']);
  }
}
