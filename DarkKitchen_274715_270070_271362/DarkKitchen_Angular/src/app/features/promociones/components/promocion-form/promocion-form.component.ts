import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { PromocionService } from '../../services/promocion.service';

@Component({
  selector: 'app-promocion-form',
  standalone: true,
  imports: [CommonModule, FormsModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatCardModule],
  templateUrl: './promocion-form.component.html',
  styleUrl: './promocion-form.component.css'
})
export class PromocionFormComponent implements OnInit {
  esEdicion = false;
  promocionId: string = '';
  error: string = '';

  promocion = {
    nombre: '',
    fechaDesde: '',
    fechaHasta: '',
    porcentajeDescuento: 0
  };

  constructor(
    private promocionService: PromocionService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.promocionId = this.route.snapshot.paramMap.get('id') || '';
    if (this.promocionId) {
      this.esEdicion = true;
      this.cargarPromocion();
    }
  }

  cargarPromocion(): void {
    this.promocionService.getAll().subscribe({
      next: (data) => {
        const promo = data.find(p => p.id === this.promocionId);
        if (promo) {
          this.promocion = {
            nombre: promo.nombre,
            fechaDesde: promo.fechaDesde.split('T')[0],
            fechaHasta: promo.fechaHasta.split('T')[0],
            porcentajeDescuento: promo.porcentajeDescuento
          };
        }
      },
      error: (err) => this.error = err.error?.mensaje || 'Error al cargar la promoción'
    });
  }

  guardar(): void {
    this.error = '';
    if (this.promocion.fechaDesde && this.promocion.fechaHasta
      && this.promocion.fechaDesde >= this.promocion.fechaHasta) {
      this.error = 'La fecha hasta debe ser posterior a la fecha desde.';
      return;
    }
    if (this.esEdicion) {
      this.promocionService.modificar(this.promocionId, this.promocion).subscribe({
        next: () => this.router.navigate(['/promociones']),
        error: (err) => this.error = err.error?.mensaje || 'Error al modificar la promoción'
      });
    } else {
      this.promocionService.crear(this.promocion).subscribe({
        next: () => this.router.navigate(['/promociones']),
        error: (err) => this.error = err.error?.mensaje || 'Error al crear la promoción'
      });
    }
  }

  cancelar(): void {
    this.router.navigate(['/promociones']);
  }
}
