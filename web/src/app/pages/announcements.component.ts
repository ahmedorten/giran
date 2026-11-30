import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, Announcement } from '../core/api.service';
import { firstBuilding } from './building';

@Component({
  selector: 'app-announcements', standalone: true, imports: [DatePipe, FormsModule],
  template: `
  <header class="head"><div><h1>الإعلانات</h1><p>أخبار العمارة لكل السكان</p></div>
    <button class="btn primary auto" (click)="open.set(!open())">+ إعلان جديد</button></header>
  @if (msg()) { <div class="toast">{{ msg() }}</div> }
  @if (open()) {
    <form class="card form col1" (ngSubmit)="add()">
      <label>العنوان<input name="t" [(ngModel)]="title" required></label>
      <label>النص<textarea name="b" rows="3" [(ngModel)]="body" required></textarea></label>
      <label class="check"><input type="checkbox" name="p" [(ngModel)]="pinned"> تثبيت الإعلان</label>
      <button class="btn primary auto" type="submit">نشر</button>
    </form>
  }
  @for (a of rows(); track a.id) {
    <article class="card ann" [class.pinned]="a.isPinned">
      <div class="top">@if (a.isPinned) { <span class="badge Urgent">مثبّت</span> }<small>{{ a.author }} · {{ a.publishedAt | date:'d/M/y' }}</small>
        <button class="btn small danger" style="margin-inline-start:auto" (click)="remove(a)">حذف</button></div>
      <h3>{{ a.title }}</h3><p>{{ a.body }}</p>
    </article>
  }`
})
export class AnnouncementsComponent {
  private api = inject(ApiService); rows = signal<Announcement[]>([]); open = signal(false); msg = signal(''); b = '';
  title = ''; body = ''; pinned = false;
  constructor() { firstBuilding().subscribe(b => { this.b = b.id; this.load(); }); }
  load() { this.api.announcements(this.b).subscribe(r => this.rows.set(r)); }
  add() {
    if (!this.title || !this.body) return;
    this.api.addAnnouncement(this.b, this.title, this.body, this.pinned).subscribe({
      next: () => { this.msg.set('تم نشر الإعلان'); this.open.set(false); this.title = ''; this.body = ''; this.pinned = false; this.load(); },
      error: () => this.msg.set('تعذر نشر الإعلان')
    });
  }
  remove(a: Announcement) { this.api.deleteAnnouncement(this.b, a.id).subscribe(() => { this.msg.set('تم حذف الإعلان'); this.load(); }); }
}
