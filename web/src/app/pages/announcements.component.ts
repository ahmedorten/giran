import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { switchMap } from 'rxjs';
import { ApiService, Announcement } from '../core/api.service';
import { firstBuilding } from './building';

@Component({
  selector: 'app-announcements', standalone: true, imports: [DatePipe],
  template: `
  <header class="head"><div><h1>الإعلانات</h1><p>أخبار العمارة لكل السكان</p></div></header>
  @for (a of rows(); track a.id) {
    <article class="card ann" [class.pinned]="a.isPinned">
      <div class="top">@if (a.isPinned) { <span class="badge Urgent">مثبّت</span> }<small>{{ a.author }} · {{ a.publishedAt | date:'d/M/y' }}</small></div>
      <h3>{{ a.title }}</h3><p>{{ a.body }}</p>
    </article>
  }`
})
export class AnnouncementsComponent {
  private api = inject(ApiService); rows = signal<Announcement[]>([]);
  constructor() { firstBuilding().pipe(switchMap(b => this.api.announcements(b.id))).subscribe(r => this.rows.set(r)); }
}
