import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class PromocionService {
  private apiUrl = 'http://localhost:5000/api/promociones';

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getHeaders(): HttpHeaders {
    return new HttpHeaders({ Authorization: this.authService.getToken() || '' });
  }

  getAll(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl, { headers: this.getHeaders() });
  }

  getVigentes(fecha: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}?fecha=${fecha}`, { headers: this.getHeaders() });
  }

  crear(promocion: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, promocion, { headers: this.getHeaders() });
  }

  modificar(id: string, promocion: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, promocion, { headers: this.getHeaders() });
  }

asociarProducto(promocionId: string, productoId: string): Observable<any> {
  return this.http.post<any>(
    `${this.apiUrl}/${promocionId}/productos`,
    `"${productoId}"`,
    { 
      headers: new HttpHeaders({ 
        'Authorization': this.authService.getToken() || '',
        'Content-Type': 'application/json'
      }) 
    }
  );
}

  desasociarProducto(promocionId: string, productoId: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${promocionId}/productos/${productoId}`, { headers: this.getHeaders() });
  }
}