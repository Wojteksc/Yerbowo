import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import type { Mocked } from 'vitest';
import { firstValueFrom, of, throwError, Observable } from 'rxjs';
import { Cart } from '../models/cart';
import { AlertifyService } from '../../core/services/alertify.service';
import { CartService } from '../services/cart.service';
import { cartResolver } from './cart.resolver';

describe('cartResolver', () => {
  let cartService: Mocked<Pick<CartService, 'get'>>;
  let router: Mocked<Pick<Router, 'navigate'>>;
  let alertify: Mocked<Pick<AlertifyService, 'error'>>;

  const route = {} as ActivatedRouteSnapshot;
  const state = {} as RouterStateSnapshot;

  const runResolver = () => TestBed.runInInjectionContext(() => cartResolver(route, state)) as Observable<Cart>;

  beforeEach(() => {
    cartService = { get: vi.fn() };
    router = { navigate: vi.fn() };
    alertify = { error: vi.fn() };

    TestBed.configureTestingModule({
      providers: [
        { provide: CartService, useValue: cartService },
        { provide: Router, useValue: router },
        { provide: AlertifyService, useValue: alertify }
      ]
    });
  });

  it('should return the cart', async () => {
    const cart = { items: [], sum: 0, totalItems: 0 } as Cart;
    cartService.get.mockReturnValue(of(cart));

    const result = await firstValueFrom(runResolver());

    expect(result).toBe(cart);
    expect(cartService.get).toHaveBeenCalled();
  });

  it('should show an error and navigate home when loading fails', async () => {
    cartService.get.mockReturnValue(throwError(() => 'error'));

    const result = await firstValueFrom(runResolver());

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
