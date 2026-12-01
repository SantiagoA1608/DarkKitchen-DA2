export interface RegistroAuditoria {
  id: string;
  fechaHora: string;
  nombreEntidad: string;
  idEntidad: string;
  descripcionCambio: string;
  usuarioResponsable: string;
}