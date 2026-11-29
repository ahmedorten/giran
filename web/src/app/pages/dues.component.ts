import { Component, inject, signal } from '@angular/core';
import { DecimalPipe, DatePipe } from '@angular/common';
import { switchMap } from 'rxjs';
import { ApiService, Due } from '../core/api.service';
import { LABELS } from '../core/auth';
import { firstBuilding } from './building';

@Component({
  selector: 'app-dues', standalone: true, imports: [DecimalPipe, DatePipe],
  template: `
  <header class="head"><div><h1>الاشتراكات الشهرية</h1><p>حالة سداد كل وحدة</p></div></header>
  <div class="card table-card"><table>
    <thead><tr><th>الشقة</th><th>الشهر</th><th>المطلوب</th><th>المدفوع</th><th>ميعاد السداد</th><th>الحالة</th></tr></thead>
    <tbody>@for (x of rows(); track x.id) {
      <tr><td>شقة {{ x.unitNumber }}</td><td dir="ltr">{{ x.period }}</td><td>{{ x.amount | number }}</td><td>{{ x.paidAmount | number }}</td>
      <td>{{ x.dueDate | date:'d/M/y' }}</td><td><span class="badge" [class]="x.status">{{ L[x.status] }}</span></td></tr>
    }</tbody></table></div>`
})
export class DuesComponent {
  private api = inject(ApiService); L = LABELS; rows = signal<Due[]>([]);
  constructor() { firstBuilding().pipe(switchMap(b => this.api.dues(b.id))).subscribe(r => this.rows.set(r)); }
}
