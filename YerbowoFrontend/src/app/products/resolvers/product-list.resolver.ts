import { inject } from '@angular/core';
import { RedirectCommand, ResolveFn, Router } from '@angular/router';
import { ProductCard } from '../models/productCard';
import { ProductService } from '../services/product.service';
import { EMPTY, Observable, of } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { AlertifyService } from '../../core/services/alertify.service';
import { PaginatedResult } from '../../shared/models/pagination';

export const productListResolver: ResolveFn<PaginatedResult<ProductCard[]>> = (
  route
): Observable<PaginatedResult<ProductCard[]> | RedirectCommand> => {
  const productService = inject(ProductService);
  const router = inject(Router);
  const alertify = inject(AlertifyService);

  const { category, subcategory } = route.params;
  const search = category ? undefined : route.queryParamMap.get('search')?.trim();
  if (!category && !search) {
    router.navigate(['/']);
    return EMPTY;
  }

  const page = search ? Number(route.queryParamMap.get('page')) : 1;
  const pageSize = 20;
  const maxOffset = 2_147_483_647;
  const pageNumber = Number.isInteger(page) && page > 0 && (page - 1) * pageSize <= maxOffset ? page : 1;
  return productService.getProducts(pageNumber, pageSize, category, subcategory, search).pipe(
    map(products => {
      const totalPages = products.pagination?.totalPages;
      if (search && totalPages > 0 && pageNumber > totalPages) {
        return new RedirectCommand(router.createUrlTree(['/sklep/szukaj'], { queryParams: { search } }), { replaceUrl: true });
      }
      return products;
    }),
    catchError(() => {
      alertify.error('Błąd podczas pobrania danych');
      router.navigate(['/']);
      return of(null);
    })
  );
};
