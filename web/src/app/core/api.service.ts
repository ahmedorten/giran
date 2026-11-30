import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';

export interface User { id: string; fullName: string; email: string; roles: string[]; }
export interface AuthResponse { accessToken: string; refreshToken: string; user: User; }
export interface BuildingSummary {
  id: string; name: string; address: string; city: string; joinCode: string; monthlyFee: number;
  unitsCount: number; residentsCount: number; expectedThisMonth: number; collectedThisMonth: number;
  spentThisMonth: number; openRequests: number; isManager: boolean;
}
export interface MaintenanceRequest {
  id: string; buildingId: string; unitNumber: string; title: string; description: string; category: string;
  priority: string; status: string; createdByName: string; createdAt: string; resolutionNote: string | null;
}
export interface Dashboard {
  buildingsCount: number; unitsCount: number; residentsCount: number; expectedThisMonth: number;
  collectedThisMonth: number; spentThisMonth: number; balanceThisMonth: number; myOutstanding: number;
  openRequests: number; collectionRate: number; buildings: BuildingSummary[]; recentRequests: MaintenanceRequest[];
}
export interface Due { id: string; unitId: string; unitNumber: string; period: string; amount: number; paidAmount: number; status: string; dueDate: string; paidAt: string | null; }
export interface Expense { id: string; category: string; title: string; amount: number; spentAt: string; vendor: string | null; createdBy: string; }
export interface Announcement { id: string; title: string; body: string; isPinned: boolean; author: string; publishedAt: string; }
export interface Statement {
  buildingName: string; period: string; expected: number; collected: number; outstanding: number; spent: number;
  balance: number; paidUnits: number; totalUnits: number; collectionRate: number;
  expensesByCategory: { category: string; total: number; count: number }[];
  unpaidDues: Due[];
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);
  private base = '/api';
  user = signal<User | null>(JSON.parse(localStorage.getItem('giran.user') ?? 'null'));

  get token() { return localStorage.getItem('giran.token'); }

  login(email: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.base}/auth/login`, { email, password }).pipe(
      tap(r => {
        localStorage.setItem('giran.token', r.accessToken);
        localStorage.setItem('giran.user', JSON.stringify(r.user));
        this.user.set(r.user);
      }));
  }
  logout() { localStorage.removeItem('giran.token'); localStorage.removeItem('giran.user'); this.user.set(null); }

  dashboard() { return this.http.get<Dashboard>(`${this.base}/dashboard`); }
  dues(b: string) { return this.http.get<Due[]>(`${this.base}/buildings/${b}/dues`); }
  expenses(b: string) { return this.http.get<Expense[]>(`${this.base}/buildings/${b}/expenses`); }
  announcements(b: string) { return this.http.get<Announcement[]>(`${this.base}/buildings/${b}/announcements`); }
  statement(b: string) { return this.http.get<Statement>(`${this.base}/buildings/${b}/statement`); }
  maintenance() { return this.http.get<MaintenanceRequest[]>(`${this.base}/maintenance`); }
  setStatus(id: string, status: string) { return this.http.patch<MaintenanceRequest>(`${this.base}/maintenance/${id}/status`, { status, resolutionNote: null }); }

  generateDues(b: string, period: string) { return this.http.post<{ created: number }>(`${this.base}/buildings/${b}/dues/generate`, { period, amountOverride: null, dueDate: null }); }
  pay(b: string, dueId: string, amount: number, method: string) { return this.http.post(`${this.base}/buildings/${b}/payments`, { dueId, amount, method, reference: null, paidAt: null, note: null }); }
  addExpense(b: string, x: { category: string; title: string; amount: number; vendor: string | null; spentAt: string }) { return this.http.post<Expense>(`${this.base}/buildings/${b}/expenses`, { ...x, description: null, receiptUrl: null }); }
  deleteExpense(b: string, id: string) { return this.http.delete(`${this.base}/buildings/${b}/expenses/${id}`); }
  addAnnouncement(b: string, title: string, body: string, isPinned: boolean) { return this.http.post<Announcement>(`${this.base}/buildings/${b}/announcements`, { buildingId: b, title, body, isPinned }); }
  deleteAnnouncement(b: string, id: string) { return this.http.delete(`${this.base}/buildings/${b}/announcements/${id}`); }
  addRequest(b: string, title: string, description: string, category: string, priority: string) { return this.http.post<MaintenanceRequest>(`${this.base}/maintenance`, { buildingId: b, unitId: null, title, description, category, priority, photoUrl: null }); }
  units(b: string) { return this.http.get<any[]>(`${this.base}/buildings/${b}/units`); }
  residents(b: string) { return this.http.get<any[]>(`${this.base}/buildings/${b}/residents`); }
}
