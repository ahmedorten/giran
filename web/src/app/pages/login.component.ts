import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../core/api.service';

@Component({
  selector: 'app-login', standalone: true, imports: [FormsModule],
  template: `
  <div class="login-wrap">
    <div class="login-art">
      <div class="logo big">ج</div>
      <h1>جيران</h1>
      <p>إدارة العمارة بقت أسهل: اشتراكات، مصروفات، صيانة وإعلانات في مكان واحد وبشفافية كاملة لكل الجيران.</p>
      <ul><li>كشف حساب شهري واضح</li><li>طلبات صيانة بمتابعة لحظية</li><li>إعلانات لكل سكان العمارة</li></ul>
    </div>
    <form class="login-card" (ngSubmit)="submit()">
      <h2>تسجيل الدخول</h2>
      <label>البريد الإلكتروني<input name="e" [(ngModel)]="email" type="email" dir="ltr" required></label>
      <label>كلمة المرور<input name="p" [(ngModel)]="password" type="password" dir="ltr" required></label>
      @if (error()) { <div class="err">{{ error() }}</div> }
      <button class="btn primary" type="submit">دخول</button>
      <div class="demo">حساب تجريبي: manager&#64;giran.app / Manager&#64;12345</div>
    </form>
  </div>`
})
export class LoginComponent {
  private api = inject(ApiService); private router = inject(Router);
  email = 'manager@giran.app'; password = 'Manager@12345'; error = signal('');
  submit() {
    this.api.login(this.email, this.password).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: () => this.error.set('البريد أو كلمة المرور غير صحيحة')
    });
  }
}
