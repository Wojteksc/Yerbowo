import { ActivatedRouteSnapshot } from '@angular/router';
import { firstValueFrom, of, throwError } from 'rxjs';
import { OrderHistoryDetail } from '../models/orderHistoryDetail';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { OrderService } from '../services/order.service';
import { OrderHistoryDetailResolver } from './order-history-detail.resolver';

describe('OrderHistoryDetailResolver', () => {
  let resolver: OrderHistoryDetailResolver;
  let orderService: jasmine.SpyObj<OrderService>;
  let alertify: jasmine.SpyObj<AlertifyService>;
  let authService: { decodedToken: { sub: number } };

  const route = { params: { id: 77 } } as unknown as ActivatedRouteSnapshot;

  beforeEach(() => {
    orderService = jasmine.createSpyObj('OrderService', ['getOrderHistoryDetail']);
    alertify = jasmine.createSpyObj('AlertifyService', ['error']);
    authService = { decodedToken: { sub: 123 } };

    resolver = new OrderHistoryDetailResolver(orderService, alertify, authService as AuthService);
  });

  it('should return order details for the current user', async () => {
    const order = { id: 77 } as OrderHistoryDetail;
    orderService.getOrderHistoryDetail.and.returnValue(of(order));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBe(order);
    expect(orderService.getOrderHistoryDetail).toHaveBeenCalledWith(123, 77);
  });

  it('should show an error and return null when loading fails', async () => {
    orderService.getOrderHistoryDetail.and.returnValue(throwError(() => 'error'));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
  });
});
