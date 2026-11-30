import { Component, inject, signal } from '@angular/core';
import { DecimalPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, Due } from '../core/api.service';
import { LABELS } from '../core/auth';
import { firstBuilding } from './building';

@Component({
  selector: 'app-dues', standalone: true, imports: [DecimalPipe, DatePipe, FormsModule],
  template: `
  <header class="head"><div><h1>الاشتراكات الشهرية</h1><p>حالة سداد كل وحدة</p></div>
    <button class="btn primary auto" (click)="open.set(!open())">+ إنشاء اشتراكات شهر</button></header>
  @if (msg()) { <div class="toast">{{ msg() }}</div> }
  @if (open()) {
    <form class="card form" (ngSubmit)="generate()">
      <label>الشهر<input type="month" name="p" [(ngModel)]="period" required dir="ltr"></label>
      <button class="btn primary auto" type="submit">إنشاء لكل الوحدات</button>
    </form>
  }
  <div class="card table-card"><table>
    <thead><tr><th>الشقة</th><th>الشهر</th><th>المطلوب</th><th>المدفوع</th><th>ميعاد السداد</th><th>الحالة</th><th></th></tr></thead>
    <tbody>@for (x of rows(); track x.id) {
      <tr><td>شقة {{ x.unitNumber }}</td><td dir="ltr">{{ x.period }}</td><td>{{ x.amount | number }}</td><td>{{ x.paidAmount | number }}</td>
      <td>{{ x.dueDate | date:'d/M/y' }}</td><td><span class="badge" [class]="x.status">{{ L[x.status] }}</span></td>
      <td>@if (x.paidAmount < x.amount) {
        @if (paying() === x.id) {
          <span class="inline"><select [(ngModel)]="method" name="m"><option value="Cash">كاش</option><option value="InstaPay">إنستاباي</option><option value="VodafoneCash">فودافون كاش</option><option value="BankTransfer">تحويل بنكي</option></select>
          <button class="btn small" (click)="pay(x)">تأكيد دفع {{ x.amount - x.paidAmount | number }}</button></span>
        } @else { <button class="btn small" (click)="paying.set(x.id)">تسجيل دفعة</button> }
      }</td></tr>
    }</tbody></table></div>`
})
export class DuesComponent {
  private api = inject(ApiService); L = LABELS; rows = signal<Due[]>([]); open = signal(false); msg = signal('');
  paying = signal(''); method = 'Cash'; b = ''; period = new Date().toISOString().slice(0, 7);
  constructor() { firstBuilding().subscribe(b => { this.b = b.id; this.load(); }); }
  load() { this.api.dues(this.b).subscribe(r => this.rows.set(r)); }
  generate() {
    this.api.generateDues(this.b, this.period).subscribe({
      next: r => { this.msg.set(r.created ? `تم إنشاء ${r.created} اشتراك لشهر ${this.period}` : 'الشهر ده متولد قبل كده'); this.open.set(false); this.load(); },
      error: () => this.msg.set('حصل خطأ أثناء إنشاء الاشتراكات')
    });
  }
  pay(x: Due) {
    this.api.pay(this.b, x.id, x.amount - x.paidAmount, this.method).subscribe({
      next: () => { this.paying.set(''); this.msg.set(`تم تسجيل دفعة شقة ${x.unitNumber}`); this.load(); },
      error: () => this.msg.set('تعذر تسجيل الدفعة')
    });
  }
}
