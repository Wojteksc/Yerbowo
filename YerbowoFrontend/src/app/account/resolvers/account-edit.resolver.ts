import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { User } from '../../shared/models/user';
import { UserService } from '../services/user.service';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';

export const accountEditResolver: ResolveFn<User> = (): Observable<User> => {
  const userService = inject(UserService);
  const authService = inject(AuthService);
  const router = inject(Router);
  const alertify = inject(AlertifyService);

  const decodedToken = authService.decodedToken;
  if (!decodedToken || !decodedToken.sub) {
    router.navigate(['/auth/logowanie']);
    return of(null);
  }

  return userService.getUser(decodedToken.sub).pipe(
    catchError(() => {
      alertify.error('Błąd podczas pobrania danych');
      router.navigate(['/moje-konto']);
      return of(null);
    })
  );
};
