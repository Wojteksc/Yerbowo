import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RegistrationEmailVerificationComponent } from './registration-email-verification.component';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { BehaviorSubject, of, throwError } from 'rxjs';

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

describe('RegistrationEmailVerificationComponent', () => {
  let component: RegistrationEmailVerificationComponent;
  let fixture: ComponentFixture<RegistrationEmailVerificationComponent>;
  let queryParams$: BehaviorSubject<{ email?: string | null; token?: string | null }>;
  let authServiceMock: { confirmEmail: jasmine.Spy };
  let alertifyMock: { success: jasmine.Spy; error: jasmine.Spy };
  let routerMock: { navigate: jasmine.Spy };

  beforeEach(async () => {
    queryParams$ = new BehaviorSubject({ email: 'test@example.com', token: 'abc123' });
    authServiceMock = {
      confirmEmail: jasmine.createSpy('confirmEmail').and.returnValue(of({}))
    };
    alertifyMock = {
      success: jasmine.createSpy('success'),
      error: jasmine.createSpy('error')
    };
    routerMock = {
      navigate: jasmine.createSpy('navigate')
    };

    await TestBed.configureTestingModule({
      declarations: [
        RegistrationEmailVerificationComponent,
        SliderStubComponent,
        ProductTabsStubComponent
      ],
      providers: [
        { provide: AuthService, useValue: authServiceMock },
        { provide: AlertifyService, useValue: alertifyMock },
        { provide: Router, useValue: routerMock },
        { provide: ActivatedRoute, useValue: { queryParams: queryParams$.asObservable() } }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(RegistrationEmailVerificationComponent);
    component = fixture.componentInstance;
  });

  afterEach(() => {
    queryParams$.complete();
  });

  it('should create', () => {
    fixture.detectChanges();

    expect(component).toBeTruthy();
  });

  it('should confirm email when email and token are present', () => {
    queryParams$.next({ email: 'test@example.com', token: 'abc123' });
    fixture.detectChanges();

    expect(authServiceMock.confirmEmail).toHaveBeenCalledWith({
      email: 'test@example.com',
      token: 'abc123'
    });
    expect(alertifyMock.success).toHaveBeenCalledWith('Adres e-mail został potwierdzony.', 0);
    expect(routerMock.navigate).toHaveBeenCalledWith(['/']);
  });

  it('should show error if email or token is missing', () => {
    queryParams$.next({ email: null, token: null });
    fixture.detectChanges();

    expect(authServiceMock.confirmEmail).not.toHaveBeenCalled();
    expect(alertifyMock.error).toHaveBeenCalledWith('Nieprawidłowy link aktywacyjny.');
    expect(routerMock.navigate).toHaveBeenCalledWith(['/']);
  });

  it('should show error and navigate when confirmEmail fails', () => {
    authServiceMock.confirmEmail.and.returnValue(throwError(() => 'Błąd potwierdzenia'));
    queryParams$.next({ email: 'test@example.com', token: 'abc123' });
    fixture.detectChanges();

    expect(alertifyMock.error).toHaveBeenCalledWith('Błąd potwierdzenia');
    expect(routerMock.navigate).toHaveBeenCalledWith(['/']);
  });
});
