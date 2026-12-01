import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { AuditoriaService } from '../../services/auditoria.service';

@Component({
  selector: 'app-auditoria',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    MatTableModule,
    MatCardModule
  ],
  templateUrl: './auditoria.component.html',
  styleUrl: './auditoria.component.css'
})
export class AuditoriaComponent {
  fechaDesde: string = '';
  fechaHasta: string = '';
  nombreEntidad: string = 'PRODUCTO';
  idEntidad: string = '';
  registros: any[] = [];
  error: string = '';
  buscado: boolean = false;
  displayedColumns = ['fechaHora', 'nombreEntidad', 'idEntidad', 'descripcionCambio', 'usuarioResponsable'];

  constructor(private auditoriaService: AuditoriaService) {}

  buscar(): void {
    this.error = '';

    if (!this.fechaDesde || !this.fechaHasta) {
      this.error = 'Las fechas son obligatorias.';
      return;
    }

    if (new Date(this.fechaDesde) >= new Date(this.fechaHasta)) {
      this.error = 'La fecha desde debe ser menor que la fecha hasta.';
      return;
    }

    this.auditoriaService.obtenerPorFiltros(
      this.fechaDesde,
      this.fechaHasta,
      this.nombreEntidad,
      this.idEntidad || undefined
    ).subscribe({
      next: (data) => {
        this.registros = data;
        this.buscado = true;
      },
      error: (err) => this.error = err.error?.mensaje || 'Error al consultar la auditoría'
    });
  }

  limpiar(): void {
    this.fechaDesde = '';
    this.fechaHasta = '';
    this.nombreEntidad = 'PRODUCTO';
    this.idEntidad = '';
    this.registros = [];
    this.buscado = false;
    this.error = '';
  }
}