import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import {
  tap,
  catchError,
  of,
  throwError,
  map,
  Observable,
  shareReplay,
} from 'rxjs';
import { environment } from '../../../environments/environment';

export interface AuthUser {
  id: number;
  displayName: string;
  email: string;
  role: 'User' | 'Admin';
}

export interface AuthCredentials {
  email: string;
  displayName: string;
  password: string;
}

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly backendUrl = `${environment.apiUrl}/Auth`;

  private readonly http = inject(HttpClient);
  private readonly currentUser = signal<AuthUser | null>(null);
  private csrfToken$: Observable<string> | undefined;

  readonly user = this.currentUser.asReadonly();

  readonly isLoggedIn = computed(() => this.currentUser() !== null);

  readonly isAdmin = computed(() => this.currentUser()?.role === 'Admin');

  getCsrfToken(): Observable<string> {
    this.csrfToken$ ??= this.http
      .get<{ token: string }>(this.backendUrl + '/Csrf')
      .pipe(
        map(({ token }) => token),
        shareReplay({ bufferSize: 1, refCount: false }),
      );

    return this.csrfToken$;
  }

  private setSessionUser(user: AuthUser | null): void {
    this.csrfToken$ = undefined;
    this.currentUser.set(user);
  }

  restoreSession() {
    return this.http.get<AuthUser>(this.backendUrl + '/Me').pipe(
      tap((user) => this.currentUser.set(user)),
      catchError((error: HttpErrorResponse) => {
        this.currentUser.set(null);

        if (error.status === 401) {
          return of(null);
        }

        return throwError(() => error);
      }),
    );
  }

  login(credentials: AuthCredentials) {
    return this.http
      .post<AuthUser>(this.backendUrl + '/Login', credentials)
      .pipe(tap((user) => this.setSessionUser(user)));
  }

  register(credentials: AuthCredentials) {
    return this.http
      .post<AuthUser>(this.backendUrl + '/Register', credentials)
      .pipe(tap((user) => this.setSessionUser(user)));
  }

  logout() {
    return this.http
      .post<void>(this.backendUrl + '/Logout', {})
      .pipe(tap(() => this.setSessionUser(null)));
  }
}
