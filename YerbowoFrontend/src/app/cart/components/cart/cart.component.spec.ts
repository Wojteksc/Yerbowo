import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CartComponent } from './cart.component';
import { ActivatedRoute, provideRouter, RouterModule } from '@angular/router';
import { of, throwError, BehaviorSubject } from 'rxjs';
import { CartService } from 'src/app/cart/services/cart.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { DataService } from 'src/app/core/services/data.service';
import { Cart } from 'src/app/cart/models/cart';
import type { Mocked } from 'vitest';

describe('CartComponent', () => {
  let component: CartComponent;
  let fixture: ComponentFixture<CartComponent>;
  let mockCartService: Mocked<Pick<CartService, 'update' | 'remove'>>;
  let mockAlertifyService: Mocked<Pick<AlertifyService, 'error' | 'success'>>;
  let dataService: DataService;

  const mockCart: Cart = {
    items: [
      {
        product: { id: 1, name: 'Yerba', price: 20, stock: 10, code: '', description: '', oldPrice: 0, state: 0, image: '', categorySlug: '', subcategorySlug: '', slug: '' },
        quantity: 2
      }
    ],
    sum: 40,
    totalItems: 2
  };

  beforeEach(async () => {
    mockCartService = { update: vi.fn(), remove: vi.fn() };
    mockAlertifyService = { error: vi.fn(), success: vi.fn() };
    const dataServiceMock = {
      cartTotal$: new BehaviorSubject<number>(2),
      changeTotalCartProducts: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [RouterModule, CartComponent],
      providers: [
        provideRouter([]),
        { provide: CartService, useValue: mockCartService },
        { provide: AlertifyService, useValue: mockAlertifyService },
        { provide: ActivatedRoute, useValue: { data: of({ cart: mockCart }) } },
        { provide: DataService, useValue: dataServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CartComponent);
    component = fixture.componentInstance;
    dataService = TestBed.inject(DataService);
    fixture.detectChanges();
  });

  it('should initialize cart data', () => {
    expect(component.cart).toEqual(mockCart);
  });

  it('should preserve item DOM elements when cart items are replaced with new objects with the same product ids', () => {
    const updatedItem = {
      product: { ...mockCart.items[0].product },
      quantity: 3
    };
    const updatedCart: Cart = { ...mockCart, items: [updatedItem], sum: 60, totalItems: 3 };

    const initialItemElement = fixture.nativeElement.querySelector('.cart-item');
    component.cart = updatedCart;
    fixture.detectChanges();

    const updatedItemElement = fixture.nativeElement.querySelector('.cart-item');
    expect(updatedItemElement).toBe(initialItemElement);
    expect((updatedItemElement.querySelector('input') as HTMLInputElement).value).toBe('3');
  });

  it('should render quantity controls with minus, value and plus in order', () => {
    const control: HTMLElement = fixture.nativeElement.querySelector('.quantity-control');
    const controls = Array.from(control.children) as HTMLElement[];

    expect(controls.map(el => el.tagName)).toEqual(['BUTTON', 'INPUT', 'BUTTON']);
    expect(controls[0].textContent?.trim()).toBe('\u2212');
    expect((controls[1] as HTMLInputElement).value).toBe('2');
    expect(controls[2].textContent?.trim()).toBe('+');
    expect(controls[0].getAttribute('aria-label')).toContain('Zmniejsz');
    expect(controls[1].getAttribute('aria-label')).toContain('Ilość');
    expect(controls[2].getAttribute('aria-label')).toContain('Zwiększ');
  });

  it('should return true if cart has items', () => {
    component.cart = {
      items: [{
        product: { id: 1, name: 'Yerba', price: 20, stock: 10, code: '', description: '', oldPrice: 0, state: 0, image: '', categorySlug: '', subcategorySlug: '', slug: '' },
        quantity: 2
      }],
      sum: 40,
      totalItems: 2
    };
    expect(component.isAnyCartItem()).toBe(true);
  });

  it('should return false if cart is empty', () => {
    component.cart = { items: [], sum: 0, totalItems: 0 };
    expect(component.isAnyCartItem()).toBe(false);
  });

  it('should not update cart if new quantity < 1 in saveRange', () => {
    const spy = vi.spyOn(component as any, 'updateCart').mockImplementation(() => {});
    component.saveRange(1, 0);
    expect(spy).not.toHaveBeenCalled();
  });

  it('should call updateCart in saveRange with valid value', () => {
    const spy = vi.spyOn(component as any, 'updateCart').mockImplementation(() => {});
    component.saveRange(1, 2);
    expect(spy).toHaveBeenCalledWith(1, 2);
  });

  it('should call updateCart in handleMinus', () => {
    const spy = vi.spyOn(component as any, 'updateCart').mockImplementation(() => {});
    component.handleMinus(1, 1);
    expect(spy).toHaveBeenCalledWith(1, 1);
  });

  it('should not call updateCart if stock exceeded in handlePlus', () => {
    component.cart = mockCart;
    const spy = vi.spyOn(component as any, 'updateCart').mockImplementation(() => {});
    component.handlePlus(1, 11);
    expect(spy).not.toHaveBeenCalled();
  });

  it('should call updateCart in handlePlus if stock not exceeded', () => {
    component.cart = mockCart;
    const spy = vi.spyOn(component as any, 'updateCart').mockImplementation(() => {});
    component.handlePlus(1, 2);
    expect(spy).toHaveBeenCalledWith(1, 2);
  });

  it('should not report exceeded stock for a product missing from the cart', () => {
    component.cart = mockCart;

    expect(component.isStockExceeded(999, 5)).toBe(false);
  });

  it('should update cart and notify on updateCart', () => {
    const updatedCart = { ...mockCart, totalItems: 3 };
    mockCartService.update.mockReturnValue(of(updatedCart));

    component['updateCart'](1, 3);
    expect(component.cart).toEqual(updatedCart);
    expect(dataService.changeTotalCartProducts).toHaveBeenCalledWith(3);
  });

  it('should handle error on updateCart', () => {
    mockCartService.update.mockReturnValue(throwError(() => 'error'));
    component['updateCart'](1, 2);
    expect(mockAlertifyService.error).toHaveBeenCalledWith('error');
  });

  it('should delete product and update cart', () => {
    const newCart = { ...mockCart, items: [], totalItems: 0 };
    mockCartService.remove.mockReturnValue(of(newCart));

    component.deleteProduct(1);
    expect(component.cart).toEqual(newCart);
    expect(mockAlertifyService.success).toHaveBeenCalled();
    expect(dataService.changeTotalCartProducts).toHaveBeenCalledWith(0);
  });

  it('should show error on failed delete', () => {
    mockCartService.remove.mockReturnValue(throwError(() => 'fail'));
    component.deleteProduct(1);
    expect(mockAlertifyService.error).toHaveBeenCalled();
  });
});
