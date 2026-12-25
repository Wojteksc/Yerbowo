import { ActivatedRouteSnapshot, Router } from '@angular/router';
import { firstValueFrom, of, throwError } from 'rxjs';
import { Cart } from '../models/cart';
import { AlertifyService } from '../../core/services/alertify.service';
import { CartService } from '../services/cart.service';
import { CartResolver } from './cart.resolver';

describe('CartResolver', () => {
  let resolver: CartResolver;
  let cartService: jasmine.SpyObj<CartService>;
  let router: jasmine.SpyObj<Router>;
  let alertify: jasmine.SpyObj<AlertifyService>;

  const route = {} as ActivatedRouteSnapshot;

  beforeEach(() => {
    cartService = jasmine.createSpyObj('CartService', ['get']);
    router = jasmine.createSpyObj('Router', ['navigate']);
    alertify = jasmine.createSpyObj('AlertifyService', ['error']);

    resolver = new CartResolver(cartService, router, alertify);
  });

  it('should return the cart', async () => {
    const cart = { items: [], sum: 0, totalItems: 0 } as Cart;
    cartService.get.and.returnValue(of(cart));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBe(cart);
    expect(cartService.get).toHaveBeenCalled();
  });

  it('should show an error and navigate home when loading fails', async () => {
    cartService.get.and.returnValue(throwError(() => 'error'));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
