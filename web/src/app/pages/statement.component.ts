import { Component, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { switchMap } from 'rxjs';
import { ApiService, Statement } from '../core/api.service';
import { LABELS } from '../core/auth';
import { firstBuilding } from './building';

@Component({
  selector: 'app-statement', standalone: true, imports: [DecimalPipe],
  template: `
  @if (s(); as s) {
  <header class="head"><div><h1>كشف الحساب الشهري</h1><p>{{ s.buildingName }} · <span dir="ltr">{{ s.period }}</span></p></div></header>
  <section class="cards">
    <div class="card kpi"><span>المتوقع</span><b>{{ s.expected | number }}</b></div>
    <div class="card kpi green"><span>المحصّل ({{ s.paidUnits }}/{{ s.totalUnits }} وحدة)</span><b>{{ s.collected | number }}</b></div>
    <div class="card kpi red"><span>المصروف</span><b>{{ s.spent | number }}</b></div>
    <div class="card kpi amber"><span>المتأخرات</span><b>{{ s.outstanding | number }}</b></div>
  </section>
  <section class="grid2">
    <div class="card"><h3>المصروفات حسب التصنيف</h3>
      @for (c of s.expensesByCategory; track c.category) {
        <div class="bar"><div class="lbl"><span>{{ L[c.category] }}</span><b>{{ c.total | number }} ج.م</b></div>
        <div class="track"><div class="fill" [style.width.%]="c.total / s.spent * 100"></div></div></div>
      }</div>
    <div class="card"><h3>وحدات لم تسدد</h3>
      @for (u of s.unpaidDues; track u.id) {
        <div class="row"><div><b>شقة {{ u.unitNumber }}</b><small>متبقي {{ u.amount - u.paidAmount | number }} ج.م</small></div>
        <span class="badge" [class]="u.status">{{ L[u.status] }}</span></div>
      }
    </div>
  </section>}`
})
export class StatementComponent {
  private api = inject(ApiService); L = LABELS; s = signal<Statement | null>(null);
  constructor() { firstBuilding().pipe(switchMap(b => this.api.statement(b.id))).subscribe(r => this.s.set(r)); }
}
