import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { ApiService } from './api.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = inject(ApiService).token;
  return next(token ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : req);
};

export const authGuard: CanActivateFn = () => {
  const api = inject(ApiService);
  return api.token ? true : inject(Router).createUrlTree(['/login']);
};

export const LABELS: Record<string, string> = {
  Paid: 'مدفوع', Pending: 'مستحق', PartiallyPaid: 'مدفوع جزئيًا', Overdue: 'متأخر', Waived: 'معفى',
  Open: 'جديد', InProgress: 'جاري التنفيذ', Resolved: 'تم الحل', Rejected: 'مرفوض',
  Low: 'منخفضة', Normal: 'عادية', High: 'عالية', Urgent: 'عاجلة',
  Plumbing: 'سباكة', Electrical: 'كهرباء', Elevator: 'أسانسير', Cleaning: 'نظافة', Security: 'أمن',
  Structural: 'إنشائي', Other: 'أخرى', Utilities: 'مرافق', Repairs: 'إصلاحات', Landscaping: 'حدائق', Salaries: 'مرتبات'
};
