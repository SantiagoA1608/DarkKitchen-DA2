import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { ProductoService } from '../../services/producto.service';
import { ProductoRequest } from '../../models/producto.model';

@Component({
  selector: 'app-producto-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    MatCheckboxModule
  ],
  templateUrl: './producto-form.component.html'
})
export class ProductoFormComponent implements OnInit {
  esEdicion: boolean = false;
  productoId: string = '';
  error: string = '';

  categorias = [
    { value: 0, label: 'Pastas' },
    { value: 1, label: 'Parrilla' }
  ];

  producto: ProductoRequest = {
    codigo: '',
    nombre: '',
    descripcion: '',
    precio: 0,
    lineaProducto: '',
    categoria: null,
    linksImagenes: [],
    estadoActivo: true
  };

  imagenesTexto: string = '';

  constructor(
    private productoService: ProductoService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.productoId = this.route.snapshot.paramMap.get('id') ?? '';
    this.esEdicion = !!this.productoId;

    if (this.esEdicion) {
      this.productoService.getById(this.productoId).subscribe({
        next: (p) => {
          this.producto = { ...p };
          
          // Defensive mapping: normalize category to numeric value if backend sent it as a string name
          if (p.categoria === 'Pastas' || p.categoria === '0' || p.categoria === 0) {
            this.producto.categoria = 0;
          } else if (p.categoria === 'Parrilla' || p.categoria === '1' || p.categoria === 1) {
            this.producto.categoria = 1;
          }
          
          this.imagenesTexto = p.linksImagenes?.join('\n') ?? '';
        }
      });
    }
  }

  guardar(): void {
    this.error = '';

    // Trim text fields to remove spaces at the beginning and end
    this.producto.nombre = (this.producto.nombre || '').trim();
    this.producto.codigo = (this.producto.codigo || '').trim();
    this.producto.descripcion = (this.producto.descripcion || '').trim();
    this.producto.lineaProducto = (this.producto.lineaProducto || '').trim();

    // Validation 1: Nombre
    if (!this.producto.nombre) {
      this.error = 'El nombre del producto es obligatorio.';
      return;
    }
    if (this.producto.nombre.length < 10) {
      this.error = 'El nombre del producto debe tener al menos 10 caracteres.';
      return;
    }

    // Validation 2: Código
    if (!this.producto.codigo) {
      this.error = 'El código del producto es obligatorio.';
      return;
    }
    if (this.producto.codigo.length < 5 || this.producto.codigo.length > 20) {
      this.error = 'El código del producto debe tener entre 5 y 20 caracteres.';
      return;
    }

    // Validation 3: Descripción
    if (!this.producto.descripcion) {
      this.error = 'La descripción es obligatoria.';
      return;
    }
    if (this.producto.descripcion.length < 20 || this.producto.descripcion.length > 500) {
      this.error = 'La descripción debe tener entre 20 y 500 caracteres.';
      return;
    }

    // Validation 4: Precio (Integer)
    if (this.producto.precio === null || this.producto.precio === undefined) {
      this.error = 'El precio es obligatorio.';
      return;
    }
    if (!Number.isInteger(Number(this.producto.precio)) || this.producto.precio < 0) {
      this.error = 'El precio debe ser un número entero (sin decimales) y positivo.';
      return;
    }
    this.producto.precio = Number(this.producto.precio);

    // Validation 5: Links de Imágenes (1 to 3)
    const links = this.imagenesTexto
      .split('\n')
      .map(l => l.trim())
      .filter(l => l.length > 0);

    if (links.length < 1) {
      this.error = 'Debe ingresar al menos 1 enlace de imagen.';
      return;
    }
    if (links.length > 3) {
      this.error = 'Se permite un máximo de 3 enlaces de imágenes (uno por línea).';
      return;
    }
    this.producto.linksImagenes = links;

    // Category Validation
    if (this.producto.categoria === null || this.producto.categoria === undefined || this.producto.categoria === '') {
      this.error = 'Debe seleccionar una categoría.';
      return;
    }
    this.producto.categoria = Number(this.producto.categoria);

    if (this.esEdicion) {
      this.productoService.update(this.productoId, this.producto).subscribe({
        next: () => this.router.navigate(['/productos']),
        error: (e) => this.error = e.error?.mensaje || e.error?.message || 'Error al modificar el producto.'
      });
    } else {
      this.productoService.create(this.producto).subscribe({
        next: () => this.router.navigate(['/productos']),
        error: (e) => this.error = e.error?.mensaje || e.error?.message || 'Error al crear el producto.'
      });
    }
  }

  cancelar(): void {
    this.router.navigate(['/productos']);
  }
}
