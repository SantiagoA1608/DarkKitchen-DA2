import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { UsuarioService } from '../../services/usuario.service';
import { UsuarioRequest, ROLES } from '../../models/usuario.model';

@Component({
  selector: 'app-usuario-form',
  standalone: true,
  imports: [CommonModule, FormsModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule],
  templateUrl: './usuario-form.component.html'
})
export class UsuarioFormComponent implements OnInit {
  esEdicion = false;
  usuarioId = '';
  error = '';
  roles = ROLES;

  usuario: UsuarioRequest = {
    nombre: '',
    apellido: '',
    email: '',
    telefono: '',
    contrasena: '',
    rol: ''
  };

  constructor(
    private usuarioService: UsuarioService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.usuarioId = this.route.snapshot.paramMap.get('id') ?? '';
    this.esEdicion = !!this.usuarioId;

    if (this.esEdicion) {
      this.usuarioService.getById(this.usuarioId).subscribe({
        next: (u) => {
          this.usuario.nombre = u.nombre;
          this.usuario.apellido = u.apellido;
          this.usuario.email = u.email;
          this.usuario.telefono = u.telefono;
          this.usuario.rol = u.rol;
          this.usuario.contrasena = '';
        }
      });
    }
  }

  guardar(): void {
    if (this.esEdicion) {
      const payload: any = { ...this.usuario };
      if (!payload.contrasena) delete payload.contrasena;
      this.usuarioService.modificar(this.usuarioId, payload).subscribe({
        next: () => this.router.navigate(['/usuarios']),
        error: (e) => this.error = e.error?.mensaje ?? 'Error al modificar'
      });
    } else {
      this.usuarioService.crear(this.usuario).subscribe({
        next: () => this.router.navigate(['/usuarios']),
        error: (e) => this.error = e.error?.mensaje ?? 'Error al crear'
      });
    }
  }

  cancelar(): void {
    this.router.navigate(['/usuarios']);
  }
}
