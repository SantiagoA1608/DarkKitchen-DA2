import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { TipoEntregaService } from '../../services/tipo-entrega.service';
import { TipoEntrega } from '../../models/tipo-entrega.model';

@Component({
  selector: 'app-tipos-entrega-list',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatButtonModule],
  templateUrl: './tipos-entrega-list.component.html'
})
export class TiposEntregaListComponent implements OnInit {
  tipos: TipoEntrega[] = [];
  error = '';
  columnas = ['nombre', 'precio', 'acciones'];

  constructor(private tipoEntregaService: TipoEntregaService, private router: Router) {}

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.tipoEntregaService.getAll().subscribe({
      next: (t) => this.tipos = t,
      error: () => this.error = 'Error al cargar tipos de envío'
    });
  }

  nuevo(): void {
    this.router.navigate(['/tipos-entrega/nuevo']);
  }

  editar(id: string): void {
    this.router.navigate(['/tipos-entrega/editar', id]);
  }
}
