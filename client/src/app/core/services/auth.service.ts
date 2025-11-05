import { Injectable, computed, signal } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { catchError, map } from 'rxjs/operators';
import { Observable, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthState, LoginRequest, LoginResponse } from '../models/auth.model';

const STORAGE_KEY = 'github-search-auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly state = signal<AuthState | null>(null);
  readonly isAuthenticated = computed(() => {
    const current = this.state();
    if (!current) {
      return false;
    }

    const expiry = new Date(current.expiresAtUtc).getTime();
    return expiry > Date.now();
  });

  constructor(private readonly http: HttpClient, private readonly router: Router) {
    this.restoreSession();
  }

  login(request: LoginRequest): Observable<void> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/auth/login`, request)
      .pipe(
        map((response) => {
          const authState: AuthState = {
            token: response.token,
            email: response.email,
            displayName: response.displayName,
            expiresAtUtc: response.expiresAtUtc
          };
          this.persist(authState);
        }),
        catchError((error) => {
          this.clear();
          return throwError(() => error);
        })
      );
  }

  logout(): void {
    this.clear();
    void this.router.navigate(['/login']);
  }

  get token(): string | null {
    return this.state()?.token ?? null;
  }

  get displayName(): string | null {
    return this.state()?.displayName ?? null;
  }

  private persist(state: AuthState): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
    this.state.set(state);
  }

  private clear(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.state.set(null);
  }

  private restoreSession(): void {
    const persisted = localStorage.getItem(STORAGE_KEY);
    if (!persisted) {
      return;
    }

    try {
      const parsed = JSON.parse(persisted) as AuthState;
      const expires = new Date(parsed.expiresAtUtc).getTime();
      if (expires > Date.now()) {
        this.state.set(parsed);
      } else {
        localStorage.removeItem(STORAGE_KEY);
      }
    } catch {
      localStorage.removeItem(STORAGE_KEY);
    }
  }
}
