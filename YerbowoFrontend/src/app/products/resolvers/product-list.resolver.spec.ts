import { ActivatedRouteSnapshot, Router } from '@angular/router';
import { firstValueFrom, of, throwError } from 'rxjs';
import { ProductCard } from '../models/productCard';
import { PaginatedResult } from '../../shared/models/pagination';
import { AlertifyService } from '../../core/services/alertify.service';
import { ProductService } from '../services/product.service';
import { ProductListResolver } from './product-list.resolver';

describe('ProductListResolver', () => {
  let resolver: ProductListResolver;
  let productService: jasmine.SpyObj<ProductService>;
  let router: jasmine.SpyObj<Router>;
  let alertify: jasmine.SpyObj<AlertifyService>;

  const route = { params: { category: 'herbata', subcategory: 'zielona' } } as unknown as ActivatedRouteSnapshot;

  beforeEach(() => {
    productService = jasmine.createSpyObj('ProductService', ['getProducts']);
    router = jasmine.createSpyObj('Router', ['navigate']);
    alertify = jasmine.createSpyObj('AlertifyService', ['error']);

    resolver = new ProductListResolver(productService, router, alertify);
  });

  it('should return the first page of products for the route category', async () => {
    const products = { result: [] } as PaginatedResult<ProductCard[]>;
    productService.getProducts.and.returnValue(of(products));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBe(products);
    expect(productService.getProducts).toHaveBeenCalledWith(1, 20, 'herbata', 'zielona');
  });

  it('should allow browsing a whole category without a subcategory', async () => {
    const categoryRoute = { params: { category: 'yerba-mate' } } as unknown as ActivatedRouteSnapshot;
    const products = { result: [] } as PaginatedResult<ProductCard[]>;
    productService.getProducts.and.returnValue(of(products));

    const result = await firstValueFrom(resolver.resolve(categoryRoute));

    expect(result).toBe(products);
    expect(productService.getProducts).toHaveBeenCalledWith(1, 20, 'yerba-mate', undefined);
  });

  it('should show an error and navigate home when loading fails', async () => {
    productService.getProducts.and.returnValue(throwError(() => 'error'));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
