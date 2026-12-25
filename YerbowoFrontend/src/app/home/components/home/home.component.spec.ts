import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HomeComponent } from './home.component';
import { AuthService } from 'src/app/auth/services/auth.service';
import { CartService } from 'src/app/cart/services/cart.service';
import { DataService } from 'src/app/core/services/data.service';
import { of, Subject } from 'rxjs';
import { Router, NavigationStart } from '@angular/router';

@Component({
  selector: 'app-slider',
  template: ''
})
class SliderStubComponent {}

@Component({
  selector: 'app-product-tabs',
  template: ''
})
class ProductTabsStubComponent {}

describe('HomeComponent', () => {
  let component: HomeComponent;
  let fixture: ComponentFixture<HomeComponent>;

  let authServiceMock: { restoreSession: jasmine.Spy };
  let cartServiceMock: { getTotalCartProducts: jasmine.Spy };
  let dataServiceMock: { changeTotalCartProducts: jasmine.Spy; cartTotal$: Subject<number> };
  let routerMock: { events: Subject<any> };

  beforeEach(async () => {
    authServiceMock = {
      restoreSession: jasmine.createSpy('restoreSession')
    };
    cartServiceMock = {
      getTotalCartProducts: jasmine.createSpy('getTotalCartProducts').and.returnValue(of(5))
    };
    dataServiceMock = {
      changeTotalCartProducts: jasmine.createSpy('changeTotalCartProducts'),
      cartTotal$: new Subject<number>()
    };
    routerMock = {
      events: new Subject<any>()
    };

    await TestBed.configureTestingModule({
      declarations: [HomeComponent, SliderStubComponent, ProductTabsStubComponent],
      providers: [
        { provide: AuthService, useValue: authServiceMock },
        { provide: CartService, useValue: cartServiceMock },
        { provide: DataService, useValue: dataServiceMock },
        { provide: Router, useValue: routerMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(HomeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    dataServiceMock.cartTotal$.complete();
    routerMock.events.complete();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should call restoreSession on init', () => {
    expect(authServiceMock.restoreSession).toHaveBeenCalled();
  });

  it('should refresh cart total on NavigationStart', () => {
    routerMock.events.next(new NavigationStart(1, '/test'));

    expect(cartServiceMock.getTotalCartProducts).toHaveBeenCalled();
    expect(dataServiceMock.changeTotalCartProducts).toHaveBeenCalledWith(5);
  });

  it('should ignore router events other than NavigationStart', () => {
    routerMock.events.next({ id: 1, url: '/test' });

    expect(cartServiceMock.getTotalCartProducts).not.toHaveBeenCalled();
    expect(dataServiceMock.changeTotalCartProducts).not.toHaveBeenCalled();
  });

  it('should update totalCartProducts from dataService.cartTotal$', () => {
    dataServiceMock.cartTotal$.next(7);

    expect(component.totalCartProducts).toBe(7);
  });
});
