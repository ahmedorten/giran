import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { firstBuilding } from './building';
import { ApiService, MaintenanceRequest } from '../core/api.service';
import { LABELS } from '../core/auth';

@Component({
  selector: 'app-maintenance', standalone: true, imports: [DatePipe, FormsModule],
  template: `
  <header class="head"><div><h1>طلبات الصيانة</h1><p>تابع الأعطال من الإبلاغ لحد الحل</p></div><button class="btn primary auto" (click)="open.set(!open())">+ طلب صيانة</button></header>
  @if (open()) {
    <form class="card form" (ngSubmit)="add()">
      <label>العنوان<input name="t" [(ngModel)]="f.title" required></label>
      <label>التصنيف<select name="c" [(ngModel)]="f.category">@for (c of cats; track c) { <option [value]="c">{{ L[c] }}</option> }</select></label>
      <label>الأولوية<select name="p" [(ngModel)]="f.priority">@for (c of prios; track c) { <option [value]="c">{{ L[c] }}</option> }</select></label>
      <label class="wide">الوصف<textarea name="d" rows="2" [(ngModel)]="f.description" required></textarea></label>
      <button class="btn primary auto" type="submit">إرسال الطلب</button>
    </form>
  }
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
  cols = ['Open', 'InProgress', 'Resolved']; open = signal(false); b = '';
  cats = ['Plumbing', 'Electrical', 'Elevator', 'Cleaning', 'Security', 'Structural', 'Other']; prios = ['Low', 'Normal', 'High', 'Urgent'];
  f = { title: '', description: '', category: 'Plumbing', priority: 'Normal' };
  add() {
    if (!this.f.title || !this.f.description) return;
    this.api.addRequest(this.b, this.f.title, this.f.description, this.f.category, this.f.priority).subscribe(n => {
      this.items.update(l => [n, ...l]); this.open.set(false); this.f.title = ''; this.f.description = '';
    });
  }
  constructor() { firstBuilding().subscribe(b => this.b = b.id); this.api.maintenance().subscribe(r => this.items.set(r)); }
  by(s: string) { return this.items().filter(i => i.status === s); }
  next(s: string) { return s === 'Open' ? 'InProgress' : s === 'InProgress' ? 'Resolved' : null; }
  move(r: MaintenanceRequest, status: string) {
    this.api.setStatus(r.id, status).subscribe(u => this.items.update(l => l.map(x => x.id === u.id ? u : x)));
  }
}
