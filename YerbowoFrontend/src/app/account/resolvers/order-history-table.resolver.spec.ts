import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import type { Mocked } from 'vitest';
import { firstValueFrom, of, throwError, Observable } from 'rxjs';
import { OrderHistoryItem } from '../models/orderHistoryItem';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { OrderService } from '../services/order.service';
import { orderHistoryTableResolver } from './order-history-table.resolver';

describe('orderHistoryTableResolver', () => {
  let orderService: Mocked<Pick<OrderService, 'getOrders'>>;
  let router: Mocked<Pick<Router, 'navigate'>>;
  let alertify: Mocked<Pick<AlertifyService, 'error'>>;
  let authService: { decodedToken: { sub: number } };

  const route = {} as ActivatedRouteSnapshot;
  const state = {} as RouterStateSnapshot;

  const runResolver = () =>
    TestBed.runInInjectionContext(() => orderHistoryTableResolver(route, state)) as Observable<OrderHistoryItem[]>;

  beforeEach(() => {
    orderService = { getOrders: vi.fn() };
    router = { navigate: vi.fn() };
    alertify = { error: vi.fn() };
    authService = { decodedToken: { sub: 123 } };

    TestBed.configureTestingModule({
      providers: [
        { provide: OrderService, useValue: orderService },
        { provide: Router, useValue: router },
        { provide: AlertifyService, useValue: alertify },
        { provide: AuthService, useValue: authService }
      ]
    });
  });

  it('should return orders for the current user', async () => {
    const orders = [{ id: 1 } as OrderHistoryItem];
    orderService.getOrders.mockReturnValue(of(orders));

    const result = await firstValueFrom(runResolver());

    expect(result).toBe(orders);
    expect(orderService.getOrders).toHaveBeenCalledWith(123);
  });

  it('should show an error and return null when loading fails', async () => {
    orderService.getOrders.mockReturnValue(throwError(() => 'error'));

    const result = await firstValueFrom(runResolver());

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).not.toHaveBeenCalled();
  });
});
