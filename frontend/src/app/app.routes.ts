import { Routes } from '@angular/router';
import { authGuard, invitadoGuard } from './core/auth/auth.guard';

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
      { path: '', pathMatch: 'full', redirectTo: 'envios/nuevo' },
    ],
  },
  { path: '**', redirectTo: '' },
];