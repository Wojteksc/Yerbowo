import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { OrderHistoryItem } from '../models/orderHistoryItem';
import { Observable, of } from 'rxjs';
import { OrderService } from '../services/order.service';
import { AuthService } from '../../auth/services/auth.service';
import { catchError } from 'rxjs/operators';
import { AlertifyService } from '../../core/services/alertify.service';

export const orderHistoryTableResolver: ResolveFn<OrderHistoryItem[]> = (): Observable<
  OrderHistoryItem[]
> => {
  const orderService = inject(OrderService);
  const authService = inject(AuthService);
  const alertify = inject(AlertifyService);

  return orderService.getOrders(authService.decodedToken.sub).pipe(
    catchError(() => {
      alertify.error('Błąd podczas pobrania danych');
      return of(null);
    })
  );
};
