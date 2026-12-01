export interface ItemPedido {
  productoId: string;
  codigo?: string;
  nombre?: string;
  precio: number;
  cantidad: number;
}

export interface Pedido {
  id: string;
  clienteId?: string;
  fecha?: string;
  estado: string;
  direccion?: string;
  montoTotal: number;
  productos: ItemPedido[];
  tipoEntrega?: string;
  costoEnvio?: number;
}

export interface PedidoResumen {
  id: string;
  fecha?: string;
  estado: string;
  montoTotal: number;
  direccion?: string;
}

export interface ItemRequest {
  productoId: string;
  cantidad: number;
}

export interface PedidoRequest {
  clienteId: string;
  listaItems: ItemRequest[];
  direccion: string;
  tipoEntregaId?: string;
}

export const ESTADOS_PEDIDO = [
  'Pendiente', 'Preparado', 'Cancelado', 'EnCamino', 'Entregado', 'NoEntregado'
];
