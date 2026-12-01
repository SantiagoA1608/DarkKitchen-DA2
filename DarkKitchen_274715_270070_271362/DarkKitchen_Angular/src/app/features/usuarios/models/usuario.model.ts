export interface Usuario {
  id: string;
  nombre: string;
  apellido: string;
  email: string;
  telefono: string;
  rol: string;
}

export interface UsuarioRequest {
  nombre: string;
  apellido: string;
  email: string;
  telefono: string;
  contrasena: string;
  rol: string;
}

export const ROLES = ['Administrativo', 'Preparador', 'Cliente'];
