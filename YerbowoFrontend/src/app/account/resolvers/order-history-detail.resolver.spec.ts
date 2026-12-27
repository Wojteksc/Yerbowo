import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import type { Mocked } from 'vitest';
import { firstValueFrom, of, throwError, Observable } from 'rxjs';
import { OrderHistoryDetail } from '../models/orderHistoryDetail';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { OrderService } from '../services/order.service';
import { orderHistoryDetailResolver } from './order-history-detail.resolver';

describe('orderHistoryDetailResolver', () => {
  let orderService: Mocked<Pick<OrderService, 'getOrderHistoryDetail'>>;
  let alertify: Mocked<Pick<AlertifyService, 'error'>>;
  let authService: { decodedToken: { sub: number } };

  const route = { params: { id: 77 } } as unknown as ActivatedRouteSnapshot;
  const state = {} as RouterStateSnapshot;

  const runResolver = () =>
    TestBed.runInInjectionContext(() => orderHistoryDetailResolver(route, state)) as Observable<OrderHistoryDetail>;

  beforeEach(() => {
    orderService = { getOrderHistoryDetail: vi.fn() };
    alertify = { error: vi.fn() };
    authService = { decodedToken: { sub: 123 } };

    TestBed.configureTestingModule({
      providers: [
        { provide: OrderService, useValue: orderService },
        { provide: AlertifyService, useValue: alertify },
        { provide: AuthService, useValue: authService }
      ]
    });
  });

  it('should return order details for the current user', async () => {
    const order = { id: 77 } as OrderHistoryDetail;
    orderService.getOrderHistoryDetail.mockReturnValue(of(order));

    const result = await firstValueFrom(runResolver());

    expect(result).toBe(order);
    expect(orderService.getOrderHistoryDetail).toHaveBeenCalledWith(123, 77);
  });

  it('should show an error and return null when loading fails', async () => {
    orderService.getOrderHistoryDetail.mockReturnValue(throwError(() => 'error'));

    const result = await firstValueFrom(runResolver());

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
  });
});
