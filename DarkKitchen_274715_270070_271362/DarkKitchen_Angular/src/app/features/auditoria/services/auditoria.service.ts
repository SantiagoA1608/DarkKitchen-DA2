import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class AuditoriaService {
  private apiUrl = 'http://localhost:5000/api/auditoria';

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getHeaders(): HttpHeaders {
    return new HttpHeaders({ Authorization: this.authService.getToken() || '' });
  }

  obtenerPorFiltros(
    fechaDesde: string,
    fechaHasta: string,
    nombreEntidad: string,
    idEntidad?: string
  ): Observable<any[]> {
    let params = new HttpParams()
      .set('fechaDesde', fechaDesde)
      .set('fechaHasta', fechaHasta)
      .set('nombreEntidad', nombreEntidad);

    if (idEntidad) {
      params = params.set('idEntidad', idEntidad);
    }

    return this.http.get<any[]>(this.apiUrl, {
      headers: this.getHeaders(),
      params
    });
  }
}