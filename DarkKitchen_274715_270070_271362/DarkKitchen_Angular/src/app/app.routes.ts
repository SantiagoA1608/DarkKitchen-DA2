import { Routes } from '@angular/router';
import { LoginComponent } from './features/auth/components/login/login.component';
import { ProductosListComponent } from './features/productos/components/productos-list/productos-list.component';
import { ProductoFormComponent } from './features/productos/components/producto-form/producto-form.component';
import { ProductoImportarComponent } from './features/productos/components/producto-importar/producto-importar.component';
import { PromocionesListComponent } from './features/promociones/components/promociones-list/promociones-list.component';
import { PromocionFormComponent } from './features/promociones/components/promocion-form/promocion-form.component';
import { PromocionProductosComponent } from './features/promociones/components/promocion-productos/promocion-productos.component';
import { AuditoriaComponent } from './features/auditoria/components/auditoria/auditoria.component';
import { PedidosListComponent } from './features/pedidos/components/pedidos-list/pedidos-list.component';
import { PedidoDetalleComponent } from './features/pedidos/components/pedido-detalle/pedido-detalle.component';
import { UsuariosListComponent } from './features/usuarios/components/usuarios-list/usuarios-list.component';
import { UsuarioFormComponent } from './features/usuarios/components/usuario-form/usuario-form.component';
import { TiposEntregaListComponent } from './features/tipos-entrega/components/tipos-entrega-list/tipos-entrega-list.component';
import { TipoEntregaFormComponent } from './features/tipos-entrega/components/tipo-entrega-form/tipo-entrega-form.component';
import { PedidoNuevoComponent } from './features/pedidos/components/pedido-nuevo/pedido-nuevo.component';
import { RegistroComponent } from './features/auth/components/registro/registro.component';
import { HomeComponent } from './features/home/home.component';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'productos', component: ProductosListComponent, canActivate: [authGuard] },
  { path: 'productos/nuevo', component: ProductoFormComponent, canActivate: [authGuard] },
  { path: 'productos/importar', component: ProductoImportarComponent, canActivate: [authGuard, roleGuard(['Administrativo'])] },
  { path: 'productos/editar/:id', component: ProductoFormComponent, canActivate: [authGuard] },
  { path: 'promociones', component: PromocionesListComponent, canActivate: [authGuard] },
  { path: 'promociones/nueva', component: PromocionFormComponent, canActivate: [authGuard] },
  { path: 'promociones/editar/:id', component: PromocionFormComponent, canActivate: [authGuard] },
  { path: 'promociones/:id/productos', component: PromocionProductosComponent, canActivate: [authGuard] },
  { path: 'auditoria', component: AuditoriaComponent, canActivate: [authGuard] },
  { path: 'pedidos', component: PedidosListComponent, canActivate: [authGuard] },
  { path: 'pedidos/nuevo', component: PedidoNuevoComponent, canActivate: [authGuard] },
  { path: 'pedidos/:id', component: PedidoDetalleComponent, canActivate: [authGuard] },
  { path: 'home', component: HomeComponent, canActivate: [authGuard] },
  { path: 'usuarios', component: UsuariosListComponent, canActivate: [authGuard] },
  { path: 'usuarios/nuevo', component: UsuarioFormComponent, canActivate: [authGuard] },
  { path: 'usuarios/editar/:id', component: UsuarioFormComponent, canActivate: [authGuard] },
  { path: 'tipos-entrega', component: TiposEntregaListComponent, canActivate: [authGuard] },
  { path: 'tipos-entrega/nuevo', component: TipoEntregaFormComponent, canActivate: [authGuard] },
  { path: 'tipos-entrega/editar/:id', component: TipoEntregaFormComponent, canActivate: [authGuard] },
  { path: 'registro', component: RegistroComponent },
  { path: '**', redirectTo: '/login' }
];
