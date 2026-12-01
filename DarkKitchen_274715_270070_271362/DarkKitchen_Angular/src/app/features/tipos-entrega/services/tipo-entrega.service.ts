import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TipoEntrega, TipoEntregaRequest } from '../models/tipo-entrega.model';

@Injectable({ providedIn: 'root' })
export class TipoEntregaService {
  private apiUrl = 'http://localhost:5000/api/tipos-entrega';

  constructor(private http: HttpClient) {}

  getAll(): Observable<TipoEntrega[]> {
    return this.http.get<TipoEntrega[]>(this.apiUrl);
  }

  getByNombre(nombre: string): Observable<TipoEntrega> {
    return this.http.get<TipoEntrega>(`${this.apiUrl}/${nombre}`);
  }

  crear(request: TipoEntregaRequest): Observable<TipoEntrega> {
    return this.http.post<TipoEntrega>(this.apiUrl, request);
  }

  modificar(id: string, request: TipoEntregaRequest): Observable<TipoEntrega> {
    return this.http.put<TipoEntrega>(`${this.apiUrl}/${id}`, request);
  }
}
