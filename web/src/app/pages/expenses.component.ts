import { Component, inject, signal } from '@angular/core';
import { DecimalPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, Expense } from '../core/api.service';
import { LABELS } from '../core/auth';
import { firstBuilding } from './building';

@Component({
  selector: 'app-expenses', standalone: true, imports: [DecimalPipe, DatePipe, FormsModule],
  template: `
  <header class="head"><div><h1>المصروفات</h1><p>كل جنيه بيتصرف من صندوق العمارة</p></div>
    <button class="btn primary auto" (click)="open.set(!open())">+ مصروف جديد</button></header>
  @if (msg()) { <div class="toast">{{ msg() }}</div> }
  @if (open()) {
    <form class="card form" (ngSubmit)="add()">
      <label>البند<input name="t" [(ngModel)]="f.title" required></label>
      <label>التصنيف<select name="c" [(ngModel)]="f.category">@for (c of cats; track c) { <option [value]="c">{{ L[c] }}</option> }</select></label>
      <label>المبلغ (ج.م)<input name="a" type="number" min="1" [(ngModel)]="f.amount" required dir="ltr"></label>
      <label>المورّد<input name="v" [(ngModel)]="f.vendor"></label>
      <label>التاريخ<input name="d" type="date" [(ngModel)]="f.date" dir="ltr"></label>
      <button class="btn primary auto" type="submit">حفظ المصروف</button>
    </form>
  }
  <div class="card table-card"><table>
    <thead><tr><th>البند</th><th>التصنيف</th><th>المورّد</th><th>التاريخ</th><th>المبلغ</th><th>سجّله</th><th></th></tr></thead>
    <tbody>@for (x of rows(); track x.id) {
      <tr><td><b>{{ x.title }}</b></td><td><span class="badge cat">{{ L[x.category] }}</span></td><td>{{ x.vendor }}</td>
      <td>{{ x.spentAt | date:'d/M/y' }}</td><td><b>{{ x.amount | number }}</b> ج.م</td><td>{{ x.createdBy }}</td>
      <td><button class="btn small danger" (click)="remove(x)">حذف</button></td></tr>
    }</tbody></table></div>`
})
export class ExpensesComponent {
  private api = inject(ApiService); L = LABELS; rows = signal<Expense[]>([]); open = signal(false); msg = signal(''); b = '';
  cats = ['Cleaning', 'Security', 'Utilities', 'Elevator', 'Repairs', 'Landscaping', 'Salaries', 'Other'];
  f = { title: '', category: 'Cleaning', amount: null as number | null, vendor: '', date: new Date().toISOString().slice(0, 10) };
  constructor() { firstBuilding().subscribe(b => { this.b = b.id; this.load(); }); }
  load() { this.api.expenses(this.b).subscribe(r => this.rows.set(r)); }
  add() {
    if (!this.f.title || !this.f.amount) return;
    this.api.addExpense(this.b, { category: this.f.category, title: this.f.title, amount: this.f.amount, vendor: this.f.vendor || null, spentAt: new Date(this.f.date).toISOString() }).subscribe({
      next: () => { this.msg.set('تم حفظ المصروف'); this.open.set(false); this.f.title = ''; this.f.amount = null; this.f.vendor = ''; this.load(); },
      error: () => this.msg.set('تعذر حفظ المصروف')
    });
  }
  remove(x: Expense) { this.api.deleteExpense(this.b, x.id).subscribe(() => { this.msg.set('تم حذف المصروف'); this.load(); }); }
}
