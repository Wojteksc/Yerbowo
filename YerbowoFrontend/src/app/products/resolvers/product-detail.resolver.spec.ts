import { ActivatedRouteSnapshot, Router } from '@angular/router';
import { firstValueFrom, of, throwError } from 'rxjs';
import { ProductDetail } from '../models/productDetail';
import { AlertifyService } from '../../core/services/alertify.service';
import { ProductService } from '../services/product.service';
import { ProductDetailResolver } from './product-detail.resolver';

describe('ProductDetailResolver', () => {
  let resolver: ProductDetailResolver;
  let productService: jasmine.SpyObj<ProductService>;
  let router: jasmine.SpyObj<Router>;
  let alertify: jasmine.SpyObj<AlertifyService>;

  const route = { params: { product: 'yerba-mate' } } as unknown as ActivatedRouteSnapshot;

  beforeEach(() => {
    productService = jasmine.createSpyObj('ProductService', ['getProduct']);
    router = jasmine.createSpyObj('Router', ['navigate']);
    alertify = jasmine.createSpyObj('AlertifyService', ['error']);

    resolver = new ProductDetailResolver(productService, router, alertify);
  });

  it('should return the requested product', async () => {
    const product = { id: 1 } as ProductDetail;
    productService.getProduct.and.returnValue(of(product));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBe(product);
    expect(productService.getProduct).toHaveBeenCalledWith('yerba-mate');
  });

  it('should show an error and navigate home when loading fails', async () => {
    productService.getProduct.and.returnValue(throwError(() => 'error'));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
