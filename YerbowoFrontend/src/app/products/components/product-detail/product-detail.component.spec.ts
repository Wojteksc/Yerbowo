import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductDetailComponent } from './product-detail.component';
import { ActivatedRoute, Params, provideRouter, RouterModule } from '@angular/router';
import { CartService } from 'src/app/cart/services/cart.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { DataService } from 'src/app/core/services/data.service';
import { BehaviorSubject, Observable, of, Subject, throwError } from 'rxjs';
import { ReactiveFormsModule } from '@angular/forms';
import type { Mock } from 'vitest';

describe('ProductDetailComponent', () => {
  let component: ProductDetailComponent;
  let fixture: ComponentFixture<ProductDetailComponent>;

  const productMock = {
    id: 1,
    code: 'P001',
    name: 'Yerba Mate Amanda',
    description: '<p>Description</p>',
    price: 12.34,
    oldPrice: 15.00,
    stock: 5,
    state: 0,
    image: 'yerba.jpg',
    category: 'Yerba Mate',
    subcategory: 'Z ziołami'
  };

  let cartServiceMock: { add: Mock };
  let alertifyServiceMock: { success: Mock; error: Mock };
  let dataServiceMock: { cartTotal$: Observable<number>; changeTotalCartProducts: Mock };
  let cartTotalSubject: Subject<number>;
  let routeParamsSubject: BehaviorSubject<Params>;

  beforeEach(async () => {
    cartTotalSubject = new Subject<number>();
    routeParamsSubject = new BehaviorSubject<Params>({
      category: 'yerba-mate',
      subcategory: 'z-ziolami',
      product: 'test-product'
    });
    cartServiceMock = {
      add: vi.fn().mockReturnValue(of({ totalItems: 3 }))
    };
    alertifyServiceMock = {
      success: vi.fn(),
      error: vi.fn()
    };
    dataServiceMock = {
      cartTotal$: cartTotalSubject.asObservable(),
      changeTotalCartProducts: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [ReactiveFormsModule, RouterModule, ProductDetailComponent],
      providers: [
        provideRouter([]),
        {
          provide: ActivatedRoute,
          useValue: {
            data: of({ product: productMock }),
            params: routeParamsSubject.asObservable()
          }
        },
        { provide: CartService, useValue: cartServiceMock },
        { provide: AlertifyService, useValue: alertifyServiceMock },
        { provide: DataService, useValue: dataServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductDetailComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    cartTotalSubject.complete();
  });

  it('should create and initialize form with product', () => {
    expect(component).toBeTruthy();
    expect(component.product).toEqual(productMock);
    expect(component.productForm).toBeDefined();
    expect(component.productForm.controls['id'].value).toBe(productMock.id);
    expect(component.productForm.controls['quantity'].value).toBe(1);
  });

  it('should disable submit button if form invalid', () => {
    component.productForm.controls['quantity'].setValue(null);
    fixture.detectChanges();
    const btn: HTMLButtonElement = fixture.nativeElement.querySelector('button[type="submit"]');
    expect(btn.disabled).toBe(true);
  });

  it('should not add product to cart when form is invalid', () => {
    component.productForm.controls['quantity'].setValue(0);

    component.onSubmit();

    expect(cartServiceMock.add).not.toHaveBeenCalled();
  });

  it('should add product to cart on submit success', () => {
    component.onSubmit();

    expect(cartServiceMock.add).toHaveBeenCalledWith(productMock.id, 1);
    expect(alertifyServiceMock.success).toHaveBeenCalledWith('Dodano do koszyka');
    expect(dataServiceMock.changeTotalCartProducts).toHaveBeenCalledWith(3);
  });

  it('should show alertify error on submit failure', () => {
    cartServiceMock.add.mockReturnValue(throwError(() => 'error'));

    component.onSubmit();

    expect(alertifyServiceMock.error).toHaveBeenCalledWith('error');
  });

  it('should render clickable breadcrumb links for category and subcategory', () => {
    const links: NodeListOf<HTMLAnchorElement> =
      fixture.nativeElement.querySelectorAll('.breadcrumbs a');

    expect(links.length).toBe(3);
    expect(links[0].textContent?.trim()).toBe('Strona główna');
    expect(links[0].getAttribute('href')).toBe('/');
    expect(links[1].textContent?.trim()).toBe('Yerba Mate');
    expect(links[1].getAttribute('href')).toBe('/sklep/yerba-mate');
    expect(links[2].textContent?.trim()).toBe('Z ziołami');
    expect(links[2].getAttribute('href')).toBe('/sklep/yerba-mate/z-ziolami');
    expect(links[1].hasAttribute('disabled')).toBe(false);
    expect(links[2].hasAttribute('disabled')).toBe(false);
  });

  it('should mark the product name as the current breadcrumb page', () => {
    const breadcrumbs: HTMLElement = fixture.nativeElement.querySelector('.breadcrumbs');
    const current = breadcrumbs.querySelector('[aria-current="page"]');

    expect(current?.textContent?.trim()).toBe('Yerba Mate Amanda');
    expect(current?.tagName).toBe('SPAN');
  });

  it('should update totalCartProducts when dataService emits new value', () => {
    cartTotalSubject.next(10);

    expect(component.totalCartProducts).toBe(10);
  });

  it('should fall back to home links when route params are missing', () => {
    routeParamsSubject.next({});
    fixture.detectChanges();

    expect(component.categorySlug).toBe('');
    expect(component.subcategorySlug).toBe('');
    expect(component.categoryLink).toEqual(['/']);
    expect(component.subcategoryLink).toEqual(['/']);
  });

  it('should use category link as subcategory link when subcategory is missing', () => {
    routeParamsSubject.next({ category: 'yerba-mate' });
    fixture.detectChanges();

    expect(component.categorySlug).toBe('yerba-mate');
    expect(component.subcategorySlug).toBe('');
    expect(component.categoryLink).toEqual(['/sklep', 'yerba-mate']);
    expect(component.subcategoryLink).toEqual(['/sklep', 'yerba-mate']);
  });
});
