import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { ProductService } from '../services/product.service';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AlertifyService } from '../../core/services/alertify.service';
import { ProductDetail } from '../models/productDetail';

export const productDetailResolver: ResolveFn<ProductDetail> = (route): Observable<ProductDetail> => {
  const productService = inject(ProductService);
  const router = inject(Router);
  const alertify = inject(AlertifyService);

  return productService.getProduct(route.params['product']).pipe(
    catchError(() => {
      alertify.error('Błąd podczas pobrania danych');
      router.navigate(['/']);
      return of(null);
    })
  );
};
