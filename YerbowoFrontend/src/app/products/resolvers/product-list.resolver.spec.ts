import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, convertToParamMap, Router, RouterStateSnapshot } from '@angular/router';
import type { Mocked } from 'vitest';
import { firstValueFrom, of, throwError, Observable } from 'rxjs';
import { ProductCard } from '../models/productCard';
import { PaginatedResult } from '../../shared/models/pagination';
import { AlertifyService } from '../../core/services/alertify.service';
import { ProductService } from '../services/product.service';
import { productListResolver } from './product-list.resolver';

describe('productListResolver', () => {
  let productService: Mocked<Pick<ProductService, 'getProducts'>>;
  let router: Mocked<Pick<Router, 'navigate'>>;
  let alertify: Mocked<Pick<AlertifyService, 'error'>>;

  const route = {
    params: { category: 'herbata', subcategory: 'zielona' }
  } as unknown as ActivatedRouteSnapshot;
  const categoryRoute = {
    params: { category: 'yerba-mate' }
  } as unknown as ActivatedRouteSnapshot;
  const state = {} as RouterStateSnapshot;

  const runResolver = (resolvedRoute: ActivatedRouteSnapshot) =>
    TestBed.runInInjectionContext(() => productListResolver(resolvedRoute, state)) as Observable<PaginatedResult<ProductCard[]>>;

  beforeEach(() => {
    productService = { getProducts: vi.fn() };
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

  it('should return the first page of products for the route category', async () => {
    const products = { result: [] } as PaginatedResult<ProductCard[]>;
    productService.getProducts.mockReturnValue(of(products));

    const result = await firstValueFrom(runResolver(route));

    expect(result).toBe(products);
    expect(productService.getProducts).toHaveBeenCalledWith(1, 20, 'herbata', 'zielona', undefined);
  });

  it('should allow browsing a whole category without a subcategory', async () => {
    const products = { result: [] } as PaginatedResult<ProductCard[]>;
    productService.getProducts.mockReturnValue(of(products));

    const result = await firstValueFrom(runResolver(categoryRoute));

    expect(result).toBe(products);
    expect(productService.getProducts).toHaveBeenCalledWith(1, 20, 'yerba-mate', undefined, undefined);
  });

  it('should redirect a blank search without requesting the catalog', () => {
    const blankRoute = { params: {}, queryParamMap: convertToParamMap({ search: ' ' }) } as ActivatedRouteSnapshot;
    runResolver(blankRoute).subscribe();
    expect(router.navigate).toHaveBeenCalledWith(['/']);
    expect(productService.getProducts).not.toHaveBeenCalled();
  });

  it('should show an error and navigate home when loading fails', async () => {
    productService.getProducts.mockReturnValue(throwError(() => 'error'));

    const result = await firstValueFrom(runResolver(route));

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
