import { Component, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { forkJoin } from 'rxjs';
import { ApiService } from '../core/api.service';
import { firstBuilding } from './building';

@Component({
  selector: 'app-residents', standalone: true, imports: [DecimalPipe],
  template: `
  <header class="head"><div><h1>السكان والوحدات</h1><p>{{ units().length }} وحدة · {{ residents().length }} ساكن</p></div></header>
  <section class="grid2 even">
    <div class="card table-card"><h3 style="padding:14px 12px 0">الوحدات</h3><table>
      <thead><tr><th>الشقة</th><th>الدور</th><th>الغرف</th><th>الاشتراك</th></tr></thead>
      <tbody>@for (u of units(); track u.id) { <tr><td><b>شقة {{ u.number }}</b></td><td>{{ u.floor === 0 ? 'الأرضي' : u.floor }}</td><td>{{ u.rooms }}</td><td>{{ u.monthlyFee | number }} ج.م</td></tr> }</tbody></table></div>
    <div class="card"><h3>السكان</h3>
      @for (r of residents(); track r.id) {
        <div class="row"><div><b>{{ r.fullName }}</b><small>شقة {{ r.unitNumber }} · <span dir="ltr">{{ r.phone }}</span></small></div>
        <span class="badge" [class.Paid]="r.isOwner">{{ r.isOwner ? 'مالك' : 'مستأجر' }}</span></div>
      }</div>
  </section>`
})
export class ResidentsComponent {
  private api = inject(ApiService); units = signal<any[]>([]); residents = signal<any[]>([]);
  constructor() { firstBuilding().subscribe(b => forkJoin([this.api.units(b.id), this.api.residents(b.id)]).subscribe(([u, r]) => { this.units.set(u); this.residents.set(r); })); }
}
