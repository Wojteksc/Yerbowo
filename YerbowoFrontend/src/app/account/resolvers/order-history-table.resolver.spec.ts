import { Router } from '@angular/router';
import { firstValueFrom, of, throwError } from 'rxjs';
import { OrderHistoryItem } from '../models/orderHistoryItem';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { OrderService } from '../services/order.service';
import { OrderHistoryTableResolver } from './order-history-table.resolver';

describe('OrderHistoryTableResolver', () => {
  let resolver: OrderHistoryTableResolver;
  let orderService: jasmine.SpyObj<OrderService>;
  let router: jasmine.SpyObj<Router>;
  let alertify: jasmine.SpyObj<AlertifyService>;
  let authService: { decodedToken: { sub: number } };

  beforeEach(() => {
    orderService = jasmine.createSpyObj('OrderService', ['getOrders']);
    router = jasmine.createSpyObj('Router', ['navigate']);
    alertify = jasmine.createSpyObj('AlertifyService', ['error']);
    authService = { decodedToken: { sub: 123 } };

    resolver = new OrderHistoryTableResolver(orderService, router, authService as AuthService, alertify);
  });

  it('should return orders for the current user', async () => {
    const orders = [{ id: 1 } as OrderHistoryItem];
    orderService.getOrders.and.returnValue(of(orders));

    const result = await firstValueFrom(resolver.resolve());

    expect(result).toBe(orders);
    expect(orderService.getOrders).toHaveBeenCalledWith(123);
  });

  it('should show an error and return null when loading fails', async () => {
    orderService.getOrders.and.returnValue(throwError(() => 'error'));

    const result = await firstValueFrom(resolver.resolve());

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).not.toHaveBeenCalled();
  });
});
