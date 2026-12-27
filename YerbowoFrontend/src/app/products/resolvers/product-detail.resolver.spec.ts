import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import type { Mocked } from 'vitest';
import { firstValueFrom, of, throwError, Observable } from 'rxjs';
import { ProductDetail } from '../models/productDetail';
import { AlertifyService } from '../../core/services/alertify.service';
import { ProductService } from '../services/product.service';
import { productDetailResolver } from './product-detail.resolver';

describe('productDetailResolver', () => {
  let productService: Mocked<Pick<ProductService, 'getProduct'>>;
  let router: Mocked<Pick<Router, 'navigate'>>;
  let alertify: Mocked<Pick<AlertifyService, 'error'>>;

  const route = { params: { product: 'yerba-mate' } } as unknown as ActivatedRouteSnapshot;
  const state = {} as RouterStateSnapshot;

  const runResolver = () =>
    TestBed.runInInjectionContext(() => productDetailResolver(route, state)) as Observable<ProductDetail>;

  beforeEach(() => {
    productService = { getProduct: vi.fn() };
    router = { navigate: vi.fn() };
    alertify = { error: vi.fn() };

    TestBed.configureTestingModule({
      providers: [
        { provide: ProductService, useValue: productService },
        { provide: Router, useValue: router },
        { provide: AlertifyService, useValue: alertify }
      ]
    });
  });

  it('should return the requested product', async () => {
    const product = { id: 1 } as ProductDetail;
    productService.getProduct.mockReturnValue(of(product));

    const result = await firstValueFrom(runResolver());

    expect(result).toBe(product);
    expect(productService.getProduct).toHaveBeenCalledWith('yerba-mate');
  });

  it('should show an error and navigate home when loading fails', async () => {
    productService.getProduct.mockReturnValue(throwError(() => 'error'));

    const result = await firstValueFrom(runResolver());

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
