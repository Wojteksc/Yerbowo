import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of } from 'rxjs';
import { AlertifyService } from '../core/services/alertify.service';
import { ProductListComponent } from './components/product-list/product-list.component';
import { productsRoutes } from './products.routes';
import { ProductService } from './services/product.service';

describe('Product search routing', () => {
  const getProducts = vi.fn((page: number) => of({
    result: [],
    pagination: { currentPage: page, itemsPerPage: 20, totalItems: 0, totalPages: 0 }
  }));
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    getProducts.mockClear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: 'sklep', children: productsRoutes }]),
        { provide: ProductService, useValue: { getProducts } },
        { provide: AlertifyService, useValue: { error: vi.fn() } }
      ]
    });
    harness = await RouterTestingHarness.create();
  });

  it('should redirect a stale page to the first page without losing the term', async () => {
    getProducts.mockReturnValueOnce(of({
      result: [],
      pagination: { currentPage: 2, itemsPerPage: 20, totalItems: 3, totalPages: 1 }
    }));
    await harness.navigateByUrl('/sklep/szukaj?search=Pipo&page=2');
    expect(TestBed.inject(Router).url).toBe('/sklep/szukaj?search=Pipo');
    expect(getProducts).toHaveBeenCalledTimes(2);
    expect(getProducts).toHaveBeenLastCalledWith(1, 20, undefined, undefined, 'Pipo');
  });

  it.each(['0', '-1', '1.5', 'abc', '2147483647'])('should request the first page for invalid page %s', async page => {
    await harness.navigateByUrl('/sklep/szukaj?search=Pipo&page=' + page);
    expect(getProducts).toHaveBeenCalledExactlyOnceWith(1, 20, undefined, undefined, 'Pipo');
  });

  it('should keep an empty result without a redirect loop', async () => {
    await harness.navigateByUrl('/sklep/szukaj?search=missing&page=2');
    expect(getProducts).toHaveBeenCalledTimes(1);
    expect(harness.routeNativeElement?.textContent).toContain('Nie znaleźliśmy pasujących produktów');
  });

  it('should keep the term across pages and reset pagination for a new search', async () => {
    const list = await harness.navigateByUrl('/sklep/szukaj?search=Amanda', ProductListComponent);
    expect(getProducts).toHaveBeenCalledWith(1, 20, undefined, undefined, 'Amanda');
    expect(harness.routeNativeElement?.textContent).toContain('Nie znaleźliśmy pasujących produktów');

    getProducts.mockReturnValueOnce(of({
      result: [],
      pagination: { currentPage: 2, itemsPerPage: 20, totalItems: 21, totalPages: 2 }
    }));
    list.pageChanged({ page: 2 });
    await harness.fixture.whenStable();
    expect(TestBed.inject(Router).url).toBe('/sklep/szukaj?search=Amanda&page=2');
    expect(getProducts).toHaveBeenLastCalledWith(2, 20, undefined, undefined, 'Amanda');

    await harness.navigateByUrl('/sklep/szukaj?search=Rosamonte');
    expect(getProducts).toHaveBeenLastCalledWith(1, 20, undefined, undefined, 'Rosamonte');
    expect(harness.routeNativeElement?.querySelector('h1')?.textContent).toContain('Rosamonte');
  });
});
