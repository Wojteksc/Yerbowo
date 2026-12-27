import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, RouterModule } from '@angular/router';
import { ReactiveFormsModule } from '@angular/forms';
import { BehaviorSubject, Observable, of, throwError } from 'rxjs';
import { ProductCardComponent } from './product-card.component';
import { CartService } from 'src/app/cart/services/cart.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { DataService } from 'src/app/core/services/data.service';
import { ProductState } from 'src/app/shared/enums/productState.enum';
import type { Mock, Mocked } from 'vitest';

describe('ProductCardComponent', () => {
  let component: ProductCardComponent;
  let fixture: ComponentFixture<ProductCardComponent>;

  let cartServiceSpy: Mocked<Pick<CartService, 'add'>>;
  let alertifySpy: Mocked<Pick<AlertifyService, 'success' | 'error'>>;
  let dataServiceSpy: { cartTotal$: Observable<number>; changeTotalCartProducts: Mock };
  let cartTotalSubject: BehaviorSubject<number>;

  beforeEach(async () => {
    cartServiceSpy = { add: vi.fn() };
    alertifySpy = { success: vi.fn(), error: vi.fn() };
    cartTotalSubject = new BehaviorSubject<number>(10);
    dataServiceSpy = {
      cartTotal$: cartTotalSubject.asObservable(),
      changeTotalCartProducts: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [RouterModule, ReactiveFormsModule, ProductCardComponent],
      providers: [
        provideRouter([]),
        { provide: CartService, useValue: cartServiceSpy },
        { provide: AlertifyService, useValue: alertifySpy },
        { provide: DataService, useValue: dataServiceSpy }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductCardComponent);
    component = fixture.componentInstance;

    component.product = {
      id: 1,
      name: 'Test Product',
      categorySlug: 'cat',
      subcategorySlug: 'subcat',
      price: 100,
      oldPrice: 150,
      state: ProductState.Promotion,
      image: 'image.jpg',
      slug: 'test-product',
      createdAt: new Date()
    };

    cartServiceSpy.add.mockReturnValue(of({ items: [], totalItems: 5, sum: 0 }));

    fixture.detectChanges();
  });

  afterEach(() => {
    cartTotalSubject.complete();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should subscribe to cartTotal$ and update totalCartProducts', () => {
    expect(component.totalCartProducts).toBe(10);

    cartTotalSubject.next(20);
    expect(component.totalCartProducts).toBe(20);
  });

  it('should render promotion box when product state is Promotion', () => {
    const promoBox = fixture.nativeElement.querySelector('.promotion-box');
    expect(promoBox).toBeTruthy();
  });

  it('should show old price if product is on promotion and oldPrice differs', () => {
    const oldPriceEl = fixture.nativeElement.querySelector('.product-old-price');
    expect(oldPriceEl).toBeTruthy();
    expect(oldPriceEl.textContent).toContain('150.00 zł');
  });

  it('should call cartService.add, show success alert and update total cart on add()', () => {
    component.add();

    expect(cartServiceSpy.add).toHaveBeenCalledWith(component.product.id);
    expect(alertifySpy.success).toHaveBeenCalledWith('Produkt został dodany do koszyka.');
    expect(dataServiceSpy.changeTotalCartProducts).toHaveBeenCalledWith(5);
  });

  it('should show error alert when adding to cart fails', () => {
    cartServiceSpy.add.mockReturnValue(throwError(() => 'Błąd koszyka'));

    component.add();

    expect(alertifySpy.error).toHaveBeenCalledWith('Błąd koszyka');
  });

  it('should not add product when cart form is invalid', () => {
    component.cartForm.controls['id'].setValue(null);

    component.add();

    expect(cartServiceSpy.add).not.toHaveBeenCalled();
  });
});
