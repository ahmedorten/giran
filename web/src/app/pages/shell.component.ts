import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ApiService } from '../core/api.service';

@Component({
  selector: 'app-shell', standalone: true, imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
  <div class="shell">
    <aside class="side">
      <div class="brand"><span class="logo">ج</span><span>جيران</span></div>
      <nav>
        @for (l of links; track l.path) {
          <a [routerLink]="l.path" routerLinkActive="active"><i>●</i>{{ l.label }}</a>
        }
      </nav>
      <div class="me">
        <div class="avatar">{{ api.user()?.fullName?.charAt(0) }}</div>
        <div><b>{{ api.user()?.fullName }}</b><small>{{ api.user()?.roles?.[0] === 'Manager' ? 'مدير العمارة' : 'ساكن' }}</small></div>
        <button class="link" (click)="logout()">خروج</button>
      </div>
    </aside>
    <main class="main"><router-outlet /></main>
  </div>`
})
export class ShellComponent {
  api = inject(ApiService); private router = inject(Router);
  links = [
    { path: '/dashboard', label: 'لوحة التحكم', icon: '●' },
    { path: '/dues', label: 'الاشتراكات', icon: '●' },
    { path: '/expenses', label: 'المصروفات', icon: '●' },
    { path: '/maintenance', label: 'الصيانة', icon: '●' },
    { path: '/announcements', label: 'الإعلانات', icon: '●' },
    { path: '/residents', label: 'السكان', icon: '●' },
    { path: '/statement', label: 'كشف الحساب', icon: '●' }
  ];
  logout() { this.api.logout(); this.router.navigate(['/login']); }
}
