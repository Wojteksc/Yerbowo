import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { ProductCard } from '../models/productCard';
import { ProductService } from '../services/product.service';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AlertifyService } from '../../core/services/alertify.service';
import { PaginatedResult } from '../../shared/models/pagination';

export const productListResolver: ResolveFn<PaginatedResult<ProductCard[]>> = (
  route
): Observable<PaginatedResult<ProductCard[]>> => {
  const productService = inject(ProductService);
  const router = inject(Router);
  const alertify = inject(AlertifyService);

  return productService.getProducts(1, 20, route.params['category'], route.params['subcategory']).pipe(
    catchError(() => {
      alertify.error('Błąd podczas pobrania danych');
      router.navigate(['/']);
      return of(null);
    })
  );
};
