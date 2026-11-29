import { HttpInterceptorFn, HttpResponse, HttpErrorResponse } from '@angular/common/http';
import { of, throwError, delay } from 'rxjs';
import { DEMO } from './demo-data';

// Static demo mode: answers API calls from captured fixtures so the UI works on static hosting.
// Maintenance status changes are kept in memory for the open tab.
let maintenance: any[] = structuredClone(DEMO.maintenance);

export const demoInterceptor: HttpInterceptorFn = (req) => {
  const path = req.url.replace(/^.*\/api\//, '');
  const ok = (body: unknown) => of(new HttpResponse({ status: 200, body })).pipe(delay(150));

  if (path === 'auth/login') {
    const b: any = req.body;
    return b?.email === 'manager@giran.app' && b?.password === 'Manager@12345'
      ? ok(DEMO.login)
      : throwError(() => new HttpErrorResponse({ status: 401, url: req.url }));
  }
  if (path === 'dashboard') return ok({ ...DEMO.dashboard, recentRequests: maintenance, openRequests: maintenance.filter(m => m.status !== 'Resolved').length });
  if (path === 'maintenance') return ok(maintenance);
  const patch = path.match(/^maintenance\/([^/]+)\/status$/);
  if (patch && req.method === 'PATCH') {
    const status = (req.body as any).status;
    maintenance = maintenance.map(m => m.id === patch[1] ? { ...m, status, resolvedAt: status === 'Resolved' ? new Date().toISOString() : null } : m);
    return ok(maintenance.find(m => m.id === patch[1]));
  }
  const m = path.match(/^buildings\/[^/]+\/(dues|expenses|announcements|statement)$/);
  if (m) return ok(DEMO[m[1]]);
  return throwError(() => new HttpErrorResponse({ status: 404, url: req.url }));
};
