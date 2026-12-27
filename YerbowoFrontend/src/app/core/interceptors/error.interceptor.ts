import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const authReq = req.clone({
    withCredentials: true
  });

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      const apiError = error.error;

      if (apiError && apiError.reason) {
        return throwError(() => apiError.reason);
      }

      return throwError(() => 'Błąd serwera.');
    })
  );
};
