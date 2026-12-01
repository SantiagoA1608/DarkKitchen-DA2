import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Pedido, PedidoResumen, PedidoRequest } from '../models/pedido.model';
import { AuthService } from '../../../core/services/auth.service';

@Injectable({ providedIn: 'root' })
export class PedidoService {
  private apiUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getHeaders(): HttpHeaders {
    return new HttpHeaders({ Authorization: this.authService.getToken() || '' });
  }

  getMisPedidos(
    clienteId: string,
    fechaDesde: string,
    fechaHasta: string,
    estado?: string
  ): Observable<PedidoResumen[]> {
    let params = new HttpParams()
      .set('fechaDesde', fechaDesde)
      .set('fechaHasta', fechaHasta);
    if (estado) params = params.set('estado', estado);
    return this.http.get<PedidoResumen[]>(
      `${this.apiUrl}/clientes/${clienteId}/pedidos`,
      { headers: this.getHeaders(), params }
    );
  }

  getPedidosByEstado(
    fechaDesde: string,
    fechaHasta: string,
    estado?: string,
    direccion?: string
  ): Observable<Pedido[]> {
    let params = new HttpParams()
      .set('fechaDesde', fechaDesde)
      .set('fechaHasta', fechaHasta);
    if (estado) params = params.set('estado', estado);
    if (direccion) params = params.set('direccion', direccion);
    return this.http.get<Pedido[]>(`${this.apiUrl}/pedidos/preparador`, { headers: this.getHeaders(), params });
  }

  getById(id: string): Observable<Pedido> {
    return this.http.get<Pedido>(`${this.apiUrl}/pedidos/${id}`, { headers: this.getHeaders() });
  }

  crear(pedido: PedidoRequest): Observable<Pedido> {
    return this.http.post<Pedido>(`${this.apiUrl}/pedidos`, pedido, { headers: this.getHeaders() });
  }

  marcarPreparado(id: string): Observable<any> {
    return this.http.patch(`${this.apiUrl}/pedidos/${id}/preparado`, {}, { headers: this.getHeaders() });
  }

  cancelar(id: string): Observable<any> {
    return this.http.patch(`${this.apiUrl}/pedidos/${id}/cancelado`, {}, { headers: this.getHeaders() });
  }

  marcarEnCamino(id: string): Observable<any> {
    return this.http.patch(`${this.apiUrl}/pedidos/${id}/en-camino`, {}, { headers: this.getHeaders() });
  }

  entregar(id: string): Observable<any> {
    return this.http.patch(`${this.apiUrl}/pedidos/${id}/entregado`, {}, { headers: this.getHeaders() });
  }

  marcarNoEntregado(id: string): Observable<any> {
    return this.http.patch(`${this.apiUrl}/pedidos/${id}/no-entregado`, {}, { headers: this.getHeaders() });
  }

  marcarDemorado(id: string): Observable<any> {
    return this.http.patch(`${this.apiUrl}/pedidos/${id}/demorado`, {}, { headers: this.getHeaders() });
  }
}