import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormsModule } from '@angular/forms';
import { PaginationComponent } from 'src/app/shared/components/pagination/pagination.component';
import { BehaviorSubject, Observable, of, throwError } from 'rxjs';
import { Params, ActivatedRoute, convertToParamMap, provideRouter, RouterModule } from '@angular/router';
import { ProductListComponent } from './product-list.component';
import { ProductService } from 'src/app/products/services/product.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { ProductCard } from 'src/app/products/models/productCard';
import { PaginatedResult } from 'src/app/shared/models/pagination';
import type { Mock } from 'vitest';

@Component({
  selector: 'app-product-card',
  template: ''
})
class MockProductCardComponent {
  @Input() product: any;
}

describe('ProductListComponent', () => {
  let component: ProductListComponent;
  let fixture: ComponentFixture<ProductListComponent>;

  const mockProducts: ProductCard[] = [
    { id: 1, name: 'Product A', categorySlug: 'cat', subcategorySlug: 'subcat', price: 10, oldPrice: 12, state: 0, image: 'img.jpg', slug: 'product-a', createdAt: new Date() }
  ];

  const paginatedMock: PaginatedResult<ProductCard[]> = {
    result: mockProducts,
    pagination: {
      currentPage: 1,
      itemsPerPage: 10,
      totalItems: 1,
      totalPages: 1
    }
  };

  const secondPageMock: PaginatedResult<ProductCard[]> = {
    result: [
      { id: 2, name: 'Product B', categorySlug: 'cat', subcategorySlug: 'subcat', price: 20, oldPrice: 25, state: 0, image: 'img2.jpg', slug: 'product-b', createdAt: new Date() }
    ],
    pagination: {
      currentPage: 2,
      itemsPerPage: 10,
      totalItems: 11,
      totalPages: 2
    }
  };

  let routeParams: BehaviorSubject<Params>;
  let activatedRouteMock: { snapshot: { params: Params }; params: Observable<Params>; data: Observable<{ products?: PaginatedResult<ProductCard[]> }> };
  let productServiceMock: { getProducts: Mock };
  let alertifyMock: { error: Mock };

  beforeEach(async () => {
    routeParams = new BehaviorSubject<Params>({ category: 'herbata', subcategory: 'zielona' });
    activatedRouteMock = {
      snapshot: {
        params: { category: 'herbata', subcategory: 'zielona' }
      },
      params: routeParams.asObservable(),
      data: of({ products: paginatedMock })
    };
    productServiceMock = {
      getProducts: vi.fn().mockReturnValue(of(paginatedMock))
    };
    alertifyMock = {
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [
        CommonModule,
        FormsModule,
        RouterModule,
        PaginationComponent,
        ProductListComponent,
        MockProductCardComponent
      ],
      providers: [
        provideRouter([]),
        { provide: ActivatedRoute, useValue: activatedRouteMock },
        { provide: ProductService, useValue: productServiceMock },
        { provide: AlertifyService, useValue: alertifyMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create component and load initial products', () => {
    expect(component).toBeTruthy();
    expect(component.products.length).toBe(1);
    expect(component.pagination.totalItems).toBe(1);
    expect(component.category).toBe('herbata');
    expect(component.subcategory).toBe('zielona');
  });

  it('should keep default products and pagination when resolver data is missing', () => {
    activatedRouteMock.data = of({});
    component.pagination = { currentPage: 1, itemsPerPage: 10, totalItems: 0, totalPages: 0 };

    component.ngOnInit();

    expect(component.products).toEqual([]);
    expect(component.pagination).toEqual({ currentPage: 1, itemsPerPage: 10, totalItems: 0, totalPages: 0 });
  });

  it('should update breadcrumb, heading and filters when route params change', () => {
    routeParams.next({ category: 'yerba-mate', subcategory: 'mocne' });
    fixture.detectChanges();

    expect(component.category).toBe('yerba-mate');
    expect(component.subcategory).toBe('mocne');

    const breadcrumb = fixture.nativeElement.querySelector('.breadcrumbs [aria-current="page"]');
    const categoryLink: HTMLAnchorElement = fixture.nativeElement.querySelector('.breadcrumbs a[href="/sklep/yerba-mate"]');
    const heading = fixture.nativeElement.querySelector('.page-title');
    expect(breadcrumb.textContent.trim()).toBe('Mocne');
    expect(categoryLink.textContent.trim()).toBe('Yerba Mate');
    expect(heading.textContent.trim()).toBe('MOCNE');
  });

  it('should render category page when route has no subcategory', () => {
    routeParams.next({ category: 'yerba-mate' });
    fixture.detectChanges();

    expect(component.category).toBe('yerba-mate');
    expect(component.subcategory).toBe('');

    const breadcrumb = fixture.nativeElement.querySelector('.breadcrumbs [aria-current="page"]');
    const heading = fixture.nativeElement.querySelector('.page-title');
    expect(breadcrumb.textContent.trim()).toBe('Yerba Mate');
    expect(heading.textContent.trim()).toBe('YERBA MATE');
    expect(fixture.nativeElement.querySelectorAll('.breadcrumbs a').length).toBe(1);

    productServiceMock.getProducts.mockReturnValue(of(secondPageMock));
    component.pageChanged({ page: 2 });
    expect(productServiceMock.getProducts).toHaveBeenCalledWith(2, 10, 'yerba-mate', '');
  });

  it('should display proper Polish labels for categories', () => {
    routeParams.next({ category: 'ziola' });
    fixture.detectChanges();

    const heading = fixture.nativeElement.querySelector('.page-title');
    expect(heading.textContent.trim()).toBe('ZIOŁA');
  });

  it('should return true if products exist', () => {
    expect(component.hasProducts).toBe(true);
  });

  it('should return false if products array is empty', () => {
    component.products = [];
    expect(component.hasProducts).toBe(false);
  });

  it('should load products on page change', () => {
    productServiceMock.getProducts.mockReturnValue(of(secondPageMock));

    component.pageChanged({ page: 2 });

    expect(productServiceMock.getProducts).toHaveBeenCalledWith(2, 10, 'herbata', 'zielona');
    expect(component.products).toEqual(secondPageMock.result);
    expect(component.pagination).toEqual(secondPageMock.pagination);
  });

  it('should handle error when loadProducts fails', () => {
    productServiceMock.getProducts.mockReturnValue(throwError(() => 'Błąd API'));

    component.loadProducts();

    expect(alertifyMock.error).toHaveBeenCalledWith('Błąd API');
  });

  it('should fall back to empty labels when route params are missing', () => {
    Object.assign(activatedRouteMock.snapshot, { queryParamMap: convertToParamMap({}) });
    routeParams.next({});
    component.ngOnInit();
    fixture.detectChanges();

    expect(component.search).toBe('');
    expect(component.category).toBe('');
    expect(component.subcategory).toBe('');
    expect(component.categoryLabel).toBe('');
    expect(component.subcategoryLabel).toBe('');
    expect(component.pageTitle).toBe('');
  });
});
