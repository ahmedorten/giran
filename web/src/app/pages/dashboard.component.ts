import { Component, inject, signal } from '@angular/core';
import { DecimalPipe, DatePipe } from '@angular/common';
import { ApiService, Dashboard } from '../core/api.service';
import { LABELS } from '../core/auth';

@Component({
  selector: 'app-dashboard', standalone: true, imports: [DecimalPipe, DatePipe],
  template: `
  @if (d(); as d) {
    <header class="head"><div><h1>أهلاً {{ api.user()?.fullName }}</h1>
      <p>{{ d.buildings[0].name }} · {{ d.buildings[0].address }}</p></div>
      <div class="chip">كود الانضمام: <b>{{ d.buildings[0].joinCode }}</b></div></header>
    <section class="cards">
      <div class="card kpi"><span>المتوقع هذا الشهر</span><b>{{ d.expectedThisMonth | number }} <small>ج.م</small></b></div>
      <div class="card kpi green"><span>المحصّل</span><b>{{ d.collectedThisMonth | number }} <small>ج.م</small></b></div>
      <div class="card kpi red"><span>المصروفات</span><b>{{ d.spentThisMonth | number }} <small>ج.م</small></b></div>
      <div class="card kpi amber"><span>طلبات صيانة مفتوحة</span><b>{{ d.openRequests }}</b></div>
    </section>
    <section class="grid2">
      <div class="card">
        <h3>نسبة التحصيل</h3>
        <div class="ring" [style.--p]="d.collectionRate"><div><b>{{ d.collectionRate }}%</b><small>{{ d.unitsCount }} وحدة</small></div></div>
        <p class="muted center">رصيد الشهر: <b [class.neg]="d.balanceThisMonth < 0">{{ d.balanceThisMonth | number }} ج.م</b></p>
      </div>
      <div class="card">
        <h3>آخر طلبات الصيانة</h3>
        @for (r of d.recentRequests; track r.id) {
          <div class="row"><div><b>{{ r.title }}</b><small>شقة {{ r.unitNumber }} · {{ r.createdAt | date:'d/M' }}</small></div>
            <span class="badge" [class]="r.status">{{ L[r.status] }}</span></div>
        }
      </div>
    </section>
  }`
})
export class DashboardComponent {
  api = inject(ApiService); L = LABELS; d = signal<Dashboard | null>(null);
  constructor() { this.api.dashboard().subscribe(x => this.d.set(x)); }
}
