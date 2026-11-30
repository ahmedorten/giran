import { Routes } from '@angular/router';
import { authGuard } from './core/auth';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./pages/login.component').then(m => m.LoginComponent) },
  {
    path: '', canActivate: [authGuard],
    loadComponent: () => import('./pages/shell.component').then(m => m.ShellComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', loadComponent: () => import('./pages/dashboard.component').then(m => m.DashboardComponent) },
      { path: 'dues', loadComponent: () => import('./pages/dues.component').then(m => m.DuesComponent) },
      { path: 'expenses', loadComponent: () => import('./pages/expenses.component').then(m => m.ExpensesComponent) },
      { path: 'maintenance', loadComponent: () => import('./pages/maintenance.component').then(m => m.MaintenanceComponent) },
      { path: 'announcements', loadComponent: () => import('./pages/announcements.component').then(m => m.AnnouncementsComponent) },
      { path: 'residents', loadComponent: () => import('./pages/residents.component').then(m => m.ResidentsComponent) },
      { path: 'statement', loadComponent: () => import('./pages/statement.component').then(m => m.StatementComponent) }
    ]
  },
  { path: '**', redirectTo: '' }
];
