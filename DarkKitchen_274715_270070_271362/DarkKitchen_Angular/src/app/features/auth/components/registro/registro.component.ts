import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-registro',
  standalone: true,
  imports: [CommonModule, FormsModule, MatFormFieldModule, MatInputModule, MatButtonModule],
  templateUrl: './registro.component.html'
})
export class RegistroComponent {
  nombre = '';
  apellido = '';
  email = '';
  contrasena = '';
  telefono = '';
  error = '';
  exito = false;

  private apiUrl = 'http://localhost:5000/api/usuarios/registro';

  constructor(private http: HttpClient, private router: Router) {}

  registrar(): void {
    const body = {
      nombre: this.nombre,
      apellido: this.apellido,
      email: this.email,
      contrasena: this.contrasena,
      telefono: this.telefono
    };

    this.http.post(this.apiUrl, body).subscribe({
      next: () => {
        this.exito = true;
        setTimeout(() => this.router.navigate(['/login']), 2000);
      },
      error: (e) => this.error = e.error?.mensaje ?? 'Error al registrarse'
    });
  }

  irALogin(): void {
    this.router.navigate(['/login']);
  }
}
