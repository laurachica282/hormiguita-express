import { Routes } from '@angular/router';
import { authGuard, invitadoGuard, coordinadorGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [invitadoGuard],
    loadComponent: () => import('./domains/auth/feature/login.page').then((m) => m.LoginPage),
  },
  {
    path: '',
    canActivate: [authGuard],
    canActivateChild: [authGuard],
    loadComponent: () => import('./core/layout/shell.component').then((m) => m.ShellComponent),
    children: [
      {
        path: 'envios/nuevo',
        loadComponent: () =>
          import('./domains/envios/feature/registro-envio/registro-envio.page').then((m) => m.RegistroEnvioPage),
      },
      {
        path: 'documentos/remesa/:numero',
        loadComponent: () => import('./domains/envios/feature/documentos/remesa.page').then((m) => m.RemesaPage),
      },
      {
        path: 'documentos/factura/:numero',
        loadComponent: () => import('./domains/envios/feature/documentos/factura.page').then((m) => m.FacturaPage),
      },
      {
        path: 'reportes/ventas',
        loadComponent: () => import('./domains/reportes/feature/reporte-ventas.page').then((m) => m.ReporteVentasPage),
      },
      {
        path: 'reportes/ventas',
        canActivate: [coordinadorGuard],
        loadComponent: () => import('./domains/reportes/feature/reporte-ventas.page').then((m) => m.ReporteVentasPage),
      },
      { path: '', pathMatch: 'full', redirectTo: 'envios/nuevo' },
    ],
  },
  { path: '**', redirectTo: '' },
];