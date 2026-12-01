export interface Producto {
  id: string;
  codigo: string;
  nombre: string;
  descripcion: string;
  precio: number;
  lineaProducto: string;
  categoria: any;
  linksImagenes: string[];
  estadoActivo: boolean;
}

export interface ProductoRequest {
  codigo: string;
  nombre: string;
  descripcion: string;
  precio: number;
  lineaProducto: string;
  categoria: any;
  linksImagenes: string[];
  estadoActivo: boolean;
}

export interface ImportadorDisponible {
  nombre: string;
  descripcion: string;
}

