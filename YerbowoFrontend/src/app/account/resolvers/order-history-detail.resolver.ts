import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { OrderService } from '../services/order.service';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AlertifyService } from '../../core/services/alertify.service';
import { OrderHistoryDetail } from '../models/orderHistoryDetail';
import { AuthService } from '../../auth/services/auth.service';

export const orderHistoryDetailResolver: ResolveFn<OrderHistoryDetail> = (
  route
): Observable<OrderHistoryDetail> => {
  const orderService = inject(OrderService);
  const alertify = inject(AlertifyService);
  const authService = inject(AuthService);

  return orderService.getOrderHistoryDetail(authService.decodedToken.sub, route.params['id']).pipe(
    catchError(() => {
      alertify.error('Błąd podczas pobrania danych');
      return of(null);
    })
  );
};
