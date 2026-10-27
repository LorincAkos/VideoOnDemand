import { HttpClient, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { switchMap } from 'rxjs';

const API_ORIGIN = 'https://localhost:7193';
export const apiAuthInterceptor: HttpInterceptorFn = (req, next) => {
 const url = new URL(req.url, window.location.origin);

  const isApiRequest =
    url.origin === API_ORIGIN &&
    /^\/api(?:\/|$)/.test(url.pathname);

  if (!isApiRequest) {
    return next(req);
  }

  const apiRequest = req.clone({
    withCredentials: true,
  });

  if (['GET', 'HEAD', 'OPTIONS'].includes(req.method)) {
    return next(apiRequest);
  }

  const http = inject(HttpClient);

  return http.get<{ token: string }>(
    `${API_ORIGIN}/api/Auth/Csrf`,
    { withCredentials: true },
  ).pipe(
    switchMap(({ token }) =>
      next(apiRequest.clone({
        setHeaders: {
          'X-CSRF-TOKEN': token,
        },
      })),
    ),
  );
};
