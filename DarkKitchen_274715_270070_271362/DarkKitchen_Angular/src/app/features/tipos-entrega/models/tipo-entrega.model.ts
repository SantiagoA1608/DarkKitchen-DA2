export interface TipoEntrega {
  id: string;
  nombre: string;
  precio: number;
}

export interface TipoEntregaRequest {
  nombre: string;
  precio: number;
}
