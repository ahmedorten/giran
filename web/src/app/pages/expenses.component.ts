import { Component, inject, signal } from '@angular/core';
import { DecimalPipe, DatePipe } from '@angular/common';
import { switchMap } from 'rxjs';
import { ApiService, Expense } from '../core/api.service';
import { LABELS } from '../core/auth';
import { firstBuilding } from './building';

@Component({
  selector: 'app-expenses', standalone: true, imports: [DecimalPipe, DatePipe],
  template: `
  <header class="head"><div><h1>المصروفات</h1><p>كل جنيه بيتصرف من صندوق العمارة</p></div></header>
  <div class="card table-card"><table>
    <thead><tr><th>البند</th><th>التصنيف</th><th>المورّد</th><th>التاريخ</th><th>المبلغ</th><th>سجّله</th></tr></thead>
    <tbody>@for (x of rows(); track x.id) {
      <tr><td><b>{{ x.title }}</b></td><td><span class="badge cat">{{ L[x.category] }}</span></td><td>{{ x.vendor }}</td>
      <td>{{ x.spentAt | date:'d/M/y' }}</td><td><b>{{ x.amount | number }}</b> ج.م</td><td>{{ x.createdBy }}</td></tr>
    }</tbody></table></div>`
})
export class ExpensesComponent {
  private api = inject(ApiService); L = LABELS; rows = signal<Expense[]>([]);
  constructor() { firstBuilding().pipe(switchMap(b => this.api.expenses(b.id))).subscribe(r => this.rows.set(r)); }
}
