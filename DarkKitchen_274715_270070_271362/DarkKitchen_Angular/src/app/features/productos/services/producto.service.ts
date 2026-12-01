import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Producto, ProductoRequest, ImportadorDisponible } from '../models/producto.model';

@Injectable({ providedIn: 'root' })
export class ProductoService {
  private apiUrl = 'http://localhost:5000/api/productos';

  constructor(private http: HttpClient) {}

  getAll(filtros?: { lineaProducto?: string; categoria?: string; nombre?: string; activo?: boolean }): Observable<Producto[]> {
    let params = new HttpParams();
    if (filtros?.lineaProducto) params = params.set('lineaProducto', filtros.lineaProducto);
    if (filtros?.categoria) params = params.set('categoria', filtros.categoria);
    if (filtros?.nombre) params = params.set('nombre', filtros.nombre);
    if (filtros?.activo !== undefined) params = params.set('activo', filtros.activo);
    return this.http.get<Producto[]>(this.apiUrl, { params });
  }

  getById(id: string): Observable<Producto> {
    return this.http.get<Producto>(`${this.apiUrl}/${id}`);
  }

  create(producto: ProductoRequest): Observable<Producto> {
    return this.http.post<Producto>(this.apiUrl, producto);
  }

  update(id: string, producto: ProductoRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, producto);
  }

  getImportadores(): Observable<ImportadorDisponible[]> {
    return this.http.get<ImportadorDisponible[]>(`${this.apiUrl}/importadores`);
  }

  importar(nombreImportador: string, archivo: File): Observable<Producto[]> {
    const formData = new FormData();
    formData.append('nombreImportador', nombreImportador);
    formData.append('archivo', archivo);
    return this.http.post<Producto[]>(`${this.apiUrl}/importacion`, formData);
  }
}
