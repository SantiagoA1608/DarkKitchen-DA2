import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { tap, switchMap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) {}

  login(email: string, contrasena: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/sesiones`, { email, contrasena }).pipe(
      tap(response => {
        localStorage.setItem('token', response.token);
      }),
      switchMap(response =>
        this.http.get<any>(`${this.apiUrl}/sesiones/me`, {
          headers: { Authorization: response.token }
        })
      ),
      tap(me => {
        localStorage.setItem('rol', me.rol);
        localStorage.setItem('usuarioId', me.usuarioId);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('rol');
    localStorage.removeItem('usuarioId');
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getRol(): string | null {
    return localStorage.getItem('rol');
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }
}