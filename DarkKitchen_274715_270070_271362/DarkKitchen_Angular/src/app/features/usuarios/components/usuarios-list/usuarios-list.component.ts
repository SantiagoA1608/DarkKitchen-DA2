import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { UsuarioService } from '../../services/usuario.service';
import { Usuario } from '../../models/usuario.model';

@Component({
  selector: 'app-usuarios-list',
  standalone: true,
  imports: [CommonModule, FormsModule, MatTableModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: './usuarios-list.component.html'
})
export class UsuariosListComponent implements OnInit {
  usuarios: Usuario[] = [];
  nombreFiltro = '';
  apellidoFiltro = '';
  error = '';
  columnas = ['nombre', 'apellido', 'email', 'telefono', 'rol', 'acciones'];

  constructor(private usuarioService: UsuarioService, private router: Router) {}

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.usuarioService.getAll(this.nombreFiltro || undefined, this.apellidoFiltro || undefined).subscribe({
      next: (res) => this.usuarios = res.usuarios ?? (res as any),
      error: () => this.error = 'Error al cargar usuarios'
    });
  }

  nuevo(): void {
    this.router.navigate(['/usuarios/nuevo']);
  }

  editar(id: string): void {
    this.router.navigate(['/usuarios/editar', id]);
  }

  eliminar(id: string): void {
    if (!confirm('¿Confirmás que querés eliminar este usuario?')) return;
    this.usuarioService.eliminar(id).subscribe({
      next: () => this.cargar(),
      error: (e) => this.error = e.error?.mensaje ?? 'Error al eliminar'
    });
  }
}
