import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Usuario, UsuarioRequest } from '../models/usuario.model';
import { AuthService } from '../../../core/services/auth.service';

@Injectable({ providedIn: 'root' })
export class UsuarioService {
  private apiUrl = 'http://localhost:5000/api/usuarios';

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getHeaders(): HttpHeaders {
    return new HttpHeaders({ Authorization: this.authService.getToken() || '' });
  }

  getAll(nombre?: string, apellido?: string): Observable<{ usuarios: Usuario[] }> {
    let params = new HttpParams();
    if (nombre) params = params.set('nombre', nombre);
    if (apellido) params = params.set('apellido', apellido);
    return this.http.get<{ usuarios: Usuario[] }>(this.apiUrl, { headers: this.getHeaders(), params });
  }

  getById(id: string): Observable<Usuario> {
    return this.http.get<Usuario>(`${this.apiUrl}/${id}`, { headers: this.getHeaders() });
  }

private rolANumero(rol: string): number {
  const roles: { [key: string]: number } = {
    'Cliente': 0,
    'Preparador': 1,
    'Administrativo': 2
  };
  return roles[rol] ?? 0;
}

crear(usuario: UsuarioRequest): Observable<Usuario> {
  const payload = { ...usuario, rol: this.rolANumero(usuario.rol) };
  return this.http.post<Usuario>(this.apiUrl, payload, { headers: this.getHeaders() });
}

  modificar(id: string, usuario: Partial<UsuarioRequest>): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, usuario, { headers: this.getHeaders() });
  }

  eliminar(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`, { headers: this.getHeaders() });
  }
}