import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Cart } from '../models/cart';
import { CartService } from '../services/cart.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';

export const cartResolver: ResolveFn<Cart> = (): Observable<Cart> => {
  const cartService = inject(CartService);
  const router = inject(Router);
  const alertify = inject(AlertifyService);

  return cartService.get().pipe(
    catchError(() => {
      alertify.error('Błąd podczas pobrania danych');
      router.navigate(['/']);
      return of(null);
    })
  );
};
