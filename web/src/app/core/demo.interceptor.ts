import { HttpInterceptorFn, HttpResponse, HttpErrorResponse } from '@angular/common/http';
import { of, throwError, delay } from 'rxjs';
import { DEMO } from './demo-data';

// Static demo mode: answers API calls from captured fixtures so the UI works on static hosting.
// Maintenance status changes are kept in memory for the open tab.
let maintenance: any[] = structuredClone(DEMO.maintenance);
const state: any = { dues: structuredClone(DEMO.dues), expenses: structuredClone(DEMO.expenses), announcements: structuredClone(DEMO.announcements) };
const uid = () => crypto.randomUUID();
const sum = (a: any[], f: (x: any) => number) => a.reduce((t, x) => t + f(x), 0);
const curPeriod = () => DEMO.statement.period;
function stats() {
  const cur = state.dues.filter((d: any) => d.period === curPeriod());
  const collected = sum(cur, d => d.paidAmount), expected = sum(cur, d => d.amount), monthExp = state.expenses.filter((e: any) => e.spentAt.startsWith(curPeriod())), spent = sum(monthExp, e => e.amount);
  const paidUnits = cur.filter((d: any) => d.paidAmount >= d.amount).length;
  const rate = expected ? Math.round(collected / expected * 100) : 0;
  const byCat: any = {}; monthExp.forEach((e: any) => { byCat[e.category] = byCat[e.category] || { category: e.category, total: 0, count: 0 }; byCat[e.category].total += e.amount; byCat[e.category].count++; });
  return { collected, expected, spent, paidUnits, rate, expensesByCategory: Object.values(byCat).sort((a: any, b: any) => b.total - a.total),
    unpaid: cur.filter((d: any) => d.paidAmount < d.amount), openRequests: maintenance.filter(m => m.status !== 'Resolved').length };
}

export const demoInterceptor: HttpInterceptorFn = (req) => {
  const path = req.url.replace(/^.*\/api\//, '');
  const ok = (body: unknown) => of(new HttpResponse({ status: 200, body })).pipe(delay(150));

  if (path === 'auth/login') {
    const b: any = req.body;
    return b?.email === 'manager@giran.app' && b?.password === 'Manager@12345'
      ? ok(DEMO.login)
      : throwError(() => new HttpErrorResponse({ status: 401, url: req.url }));
  }
  if (path === 'dashboard') { const t = stats(); return ok({ ...DEMO.dashboard, recentRequests: maintenance.slice(0, 5), openRequests: t.openRequests, collectedThisMonth: t.collected, expectedThisMonth: t.expected, spentThisMonth: t.spent, balanceThisMonth: t.collected - t.spent, collectionRate: t.rate }); }
  if (path === 'maintenance' && req.method === 'POST') {
    const b: any = req.body; const n = { id: uid(), buildingId: b.buildingId, buildingName: DEMO.dashboard.buildings[0].name, unitNumber: '-', title: b.title, description: b.description, category: b.category, priority: b.priority, status: 'Open', createdByName: DEMO.login.user.fullName, createdAt: new Date().toISOString(), resolutionNote: null, resolvedAt: null };
    maintenance = [n, ...maintenance]; return ok(n);
  }
  if (path === 'maintenance') return ok(maintenance);
  const patch = path.match(/^maintenance\/([^/]+)\/status$/);
  if (patch && req.method === 'PATCH') {
    const status = (req.body as any).status;
    maintenance = maintenance.map(m => m.id === patch[1] ? { ...m, status, resolvedAt: status === 'Resolved' ? new Date().toISOString() : null } : m);
    return ok(maintenance.find(m => m.id === patch[1]));
  }
  const m = path.match(/^buildings\/[^/]+\/(dues\/generate|dues|expenses|announcements|statement|payments|units|residents)(?:\/([^/]+))?$/);
  if (m) {
    const [, what, id] = m; const body: any = req.body;
    if (what === 'statement') { const t = stats(); return ok({ ...DEMO.statement, expected: t.expected, collected: t.collected, outstanding: t.expected - t.collected, spent: t.spent, balance: t.collected - t.spent, paidUnits: t.paidUnits, collectionRate: t.rate, expensesByCategory: t.expensesByCategory, unpaidDues: t.unpaid }); }
    if (what === 'dues/generate') {
      const units = new Map<string, any>(); state.dues.forEach((d: any) => units.set(d.unitId, d));
      if (state.dues.some((d: any) => d.period === body.period)) return ok({ created: 0 });
      units.forEach((d, unitId) => state.dues.push({ id: uid(), unitId, unitNumber: d.unitNumber, period: body.period, amount: 350, paidAmount: 0, status: 'Pending', dueDate: body.period + '-10T00:00:00', paidAt: null, note: null }));
      return ok({ created: units.size });
    }
    if (what === 'payments' && req.method === 'POST') {
      const d = state.dues.find((x: any) => x.id === body.dueId); if (!d) return throwError(() => new HttpErrorResponse({ status: 404, url: req.url }));
      d.paidAmount = Math.min(d.amount, d.paidAmount + body.amount); d.status = d.paidAmount >= d.amount ? 'Paid' : 'PartiallyPaid'; d.paidAt = new Date().toISOString(); return ok({ id: uid() });
    }
    if (what === 'dues') return ok([...state.dues].sort((a: any, b: any) => b.period.localeCompare(a.period) || a.unitNumber.localeCompare(b.unitNumber, undefined, { numeric: true })));
    if (what === 'expenses') {
      if (req.method === 'POST') { const n = { id: uid(), ...body, createdBy: DEMO.login.user.fullName }; state.expenses = [n, ...state.expenses]; return ok(n); }
      if (req.method === 'DELETE') { state.expenses = state.expenses.filter((e: any) => e.id !== id); return ok({}); }
    }
    if (what === 'announcements') {
      if (req.method === 'POST') { const n = { id: uid(), title: body.title, body: body.body, isPinned: body.isPinned, author: DEMO.login.user.fullName, publishedAt: new Date().toISOString() }; state.announcements = [n, ...state.announcements]; return ok(n); }
      if (req.method === 'DELETE') { state.announcements = state.announcements.filter((e: any) => e.id !== id); return ok({}); }
    }
    if (what === 'units' || what === 'residents') return ok(DEMO[what]);
    return ok(state[what]);
  }
  return throwError(() => new HttpErrorResponse({ status: 404, url: req.url }));
};
