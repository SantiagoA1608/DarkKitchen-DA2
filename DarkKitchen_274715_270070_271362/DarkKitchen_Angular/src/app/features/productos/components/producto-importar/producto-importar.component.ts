import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { ProductoService } from '../../services/producto.service';
import { ImportadorDisponible, Producto } from '../../models/producto.model';

@Component({
  selector: 'app-producto-importar',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatProgressBarModule
  ],
  templateUrl: './producto-importar.component.html',
  styleUrl: './producto-importar.component.css'
})
export class ProductoImportarComponent implements OnInit {
  importadores: ImportadorDisponible[] = [];
  importForm: FormGroup;
  selectedFile: File | null = null;
  fileError: string | null = null;
  loading = false;
  success = false;
  error: string | null = null;
  importedProducts: Producto[] = [];
  dragOver = false;

  constructor(
    private fb: FormBuilder,
    private productoService: ProductoService,
    private router: Router
  ) {
    this.importForm = this.fb.group({
      importerName: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.cargarImportadores();
  }

  cargarImportadores(): void {
    this.loading = true;
    this.productoService.getImportadores().subscribe({
      next: (data) => {
        this.importadores = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'No se pudieron cargar los importadores disponibles. Verifique la conexión con el servidor.';
        this.loading = false;
        console.error(err);
      }
    });
  }

  selectImporter(name: string): void {
    this.importForm.patchValue({ importerName: name });
    this.importForm.get('importerName')?.markAsDirty();
  }

  get selectedImporterName(): string {
    return this.importForm.get('importerName')?.value;
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.dragOver = true;
  }

  onDragLeave(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.dragOver = false;
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.dragOver = false;
    this.fileError = null;

    if (event.dataTransfer?.files && event.dataTransfer.files.length > 0) {
      const file = event.dataTransfer.files[0];
      this.validateAndSetFile(file);
    }
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.fileError = null;

    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      this.validateAndSetFile(file);
    }
  }

  validateAndSetFile(file: File): void {
    if (file.size === 0) {
      this.fileError = 'El archivo seleccionado está vacío.';
      this.selectedFile = null;
      return;
    }
    
    this.selectedFile = file;
    this.error = null;
  }

  removeFile(): void {
    this.selectedFile = null;
    this.fileError = null;
  }

  submitImport(): void {
    if (this.importForm.invalid || !this.selectedFile) {
      this.error = 'Por favor, seleccione un importador y un archivo válido.';
      return;
    }

    this.loading = true;
    this.success = false;
    this.error = null;
    this.importedProducts = [];

    const importerName = this.importForm.value.importerName;

    this.productoService.importar(importerName, this.selectedFile).subscribe({
      next: (products) => {
        this.importedProducts = products;
        this.success = true;
        this.loading = false;
        this.selectedFile = null;
        this.importForm.reset();
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error?.mensaje || err.error?.message || 'Ocurrió un error inesperado al importar los productos. Verifique el formato del archivo.';
        console.error(err);
      }
    });
  }

  cancelar(): void {
    this.router.navigate(['/productos']);
  }
}
