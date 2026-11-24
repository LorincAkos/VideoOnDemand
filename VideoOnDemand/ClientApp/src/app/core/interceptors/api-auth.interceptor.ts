import { HttpClient, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { switchMap } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { environment } from '../../../environments/environment';

const API_ORIGIN = new URL(environment.apiUrl).origin;
export const apiAuthInterceptor: HttpInterceptorFn = (req, next) => {
  const url = new URL(req.url, window.location.origin);

  const isApiRequest =
    url.origin === API_ORIGIN && /^\/api(?:\/|$)/.test(url.pathname);

  if (!isApiRequest) {
    return next(req);
  }

  const apiRequest = req.clone({
    withCredentials: true,
  });

  if (['GET', 'HEAD', 'OPTIONS'].includes(req.method)) {
    return next(apiRequest);
  }

  const authService = inject(AuthService);

  return authService.getCsrfToken().pipe(
    switchMap((token) =>
      next(
        apiRequest.clone({
          setHeaders: {
            'X-CSRF-TOKEN': token,
          },
        }),
      ),
    ),
  );
};
