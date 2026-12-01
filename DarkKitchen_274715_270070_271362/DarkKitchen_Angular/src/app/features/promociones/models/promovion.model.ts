export interface Promocion {
  id: string;
  nombre: string;
  fechaDesde: string;
  fechaHasta: string;
  porcentajeDescuento: number;
  productos: Producto[];
}

export interface Producto {
  id: string;
  nombre: string;
  codigo: string;
}