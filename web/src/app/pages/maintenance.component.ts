import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ApiService, MaintenanceRequest } from '../core/api.service';
import { LABELS } from '../core/auth';

@Component({
  selector: 'app-maintenance', standalone: true, imports: [DatePipe],
  template: `
  <header class="head"><div><h1>طلبات الصيانة</h1><p>تابع الأعطال من الإبلاغ لحد الحل</p></div></header>
  <section class="kanban">
    @for (col of cols; track col) {
      <div class="col"><h3>{{ L[col] }} <span class="count">{{ by(col).length }}</span></h3>
        @for (r of by(col); track r.id) {
          <div class="card ticket">
            <div class="top"><span class="badge cat">{{ L[r.category] }}</span><span class="badge" [class]="r.priority">{{ L[r.priority] }}</span></div>
            <b>{{ r.title }}</b><p>{{ r.description }}</p>
            <small>شقة {{ r.unitNumber }} · {{ r.createdByName }} · {{ r.createdAt | date:'d/M' }}</small>
            @if (next(r.status); as n) { <button class="btn small" (click)="move(r, n)">انقل إلى: {{ L[n] }}</button> }
          </div>
        }
      </div>
    }
  </section>`
})
export class MaintenanceComponent {
  private api = inject(ApiService); L = LABELS; items = signal<MaintenanceRequest[]>([]);
  cols = ['Open', 'InProgress', 'Resolved'];
  constructor() { this.api.maintenance().subscribe(r => this.items.set(r)); }
  by(s: string) { return this.items().filter(i => i.status === s); }
  next(s: string) { return s === 'Open' ? 'InProgress' : s === 'InProgress' ? 'Resolved' : null; }
  move(r: MaintenanceRequest, status: string) {
    this.api.setStatus(r.id, status).subscribe(u => this.items.update(l => l.map(x => x.id === u.id ? u : x)));
  }
}
