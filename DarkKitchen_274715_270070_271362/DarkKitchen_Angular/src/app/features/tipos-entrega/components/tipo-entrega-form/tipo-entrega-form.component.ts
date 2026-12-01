import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { TipoEntregaService } from '../../services/tipo-entrega.service';
import { TipoEntregaRequest } from '../../models/tipo-entrega.model';

@Component({
  selector: 'app-tipo-entrega-form',
  standalone: true,
  imports: [CommonModule, FormsModule, MatFormFieldModule, MatInputModule, MatButtonModule],
  templateUrl: './tipo-entrega-form.component.html'
})
export class TipoEntregaFormComponent implements OnInit {
  esEdicion = false;
  tipoId = '';
  error = '';

  tipo: TipoEntregaRequest = {
    nombre: '',
    precio: 0
  };

  constructor(
    private tipoEntregaService: TipoEntregaService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.tipoId = this.route.snapshot.paramMap.get('id') ?? '';
    this.esEdicion = !!this.tipoId;

    if (this.esEdicion) {
      // Buscamos en la lista y filtramos por id
      this.tipoEntregaService.getAll().subscribe({
        next: (tipos) => {
          const encontrado = tipos.find(t => t.id === this.tipoId);
          if (encontrado) {
            this.tipo.nombre = encontrado.nombre;
            this.tipo.precio = encontrado.precio;
          }
        }
      });
    }
  }

  guardar(): void {
    if (this.esEdicion) {
      this.tipoEntregaService.modificar(this.tipoId, this.tipo).subscribe({
        next: () => this.router.navigate(['/tipos-entrega']),
        error: (e) => this.error = e.error?.mensaje ?? 'Error al modificar'
      });
    } else {
      this.tipoEntregaService.crear(this.tipo).subscribe({
        next: () => this.router.navigate(['/tipos-entrega']),
        error: (e) => this.error = e.error?.mensaje ?? 'Error al crear'
      });
    }
  }

  cancelar(): void {
    this.router.navigate(['/tipos-entrega']);
  }
}
