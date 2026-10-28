import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { tap, catchError, of, throwError } from 'rxjs';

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
  providedIn: 'root'
})
export class AuthService {
  private readonly backendUrl = 'https://localhost:7193/api/';

  private readonly http = inject(HttpClient);
  private readonly currentUser = signal<AuthUser | null>(null);

  readonly user = this.currentUser.asReadonly();

  readonly isLoggedIn = computed(
    () => this.currentUser() !== null,
  );

  readonly isAdmin = computed(
    () => this.currentUser()?.role === 'Admin',
  );

  restoreSession() {
    return this.http.get<AuthUser>(this.backendUrl +'Auth/Me').pipe(
      tap(user => this.currentUser.set(user)),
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
      .post<AuthUser>(this.backendUrl + 'Auth/Login', credentials)
      .pipe(tap(user => this.currentUser.set(user)));
  }

  register(credentials: AuthCredentials) {
    return this.http
      .post<AuthUser>(this.backendUrl + 'Auth/Register', credentials)
      .pipe(tap(user => this.currentUser.set(user)));
  }

  logout() {
    return this.http
      .post<void>(this.backendUrl + 'Auth/Logout', {})
      .pipe(tap(() => this.currentUser.set(null)));
  }
}
