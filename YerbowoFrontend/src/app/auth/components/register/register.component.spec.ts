import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';

import { RegisterComponent } from './register.component';
import { AuthService } from 'src/app/auth/services/auth.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import type { Mocked } from 'vitest';

describe('RegisterComponent', () => {
  let component: RegisterComponent;
  let fixture: ComponentFixture<RegisterComponent>;
  let authServiceSpy: Mocked<Pick<AuthService, 'register'>>;
  let alertifySpy: Mocked<Pick<AlertifyService, 'success' | 'error'>>;
  let routerSpy: Mocked<Pick<Router, 'navigate'>>;

  beforeEach(async () => {
    authServiceSpy = { register: vi.fn() };
    alertifySpy = { success: vi.fn(), error: vi.fn() };
    routerSpy = { navigate: vi.fn() };

    await TestBed.configureTestingModule({
      imports: [ReactiveFormsModule, RegisterComponent],
      providers: [
        { provide: AuthService, useValue: authServiceSpy },
        { provide: AlertifyService, useValue: alertifySpy },
        { provide: Router, useValue: routerSpy }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(RegisterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component and initialize form controls', () => {
    expect(component).toBeTruthy();
    const form = component.registerForm;
    expect(form).toBeTruthy();
    expect(form.get('firstName')).toBeTruthy();
    expect(form.get('lastName')).toBeTruthy();
    expect(form.get('email')).toBeTruthy();
    expect(form.get('confirmEmail')).toBeTruthy();
    expect(form.get('password')).toBeTruthy();
    expect(form.get('confirmPassword')).toBeTruthy();
  });

  it('should mark required fields as invalid when empty', () => {
    const form = component.registerForm;
    form.patchValue({
      firstName: '',
      lastName: '',
      email: '',
      confirmEmail: '',
      password: '',
      confirmPassword: '',
    });

    expect(form.get('firstName').valid).toBe(false);
    expect(form.get('lastName').valid).toBe(false);
    expect(form.get('email').valid).toBe(false);
    expect(form.get('confirmEmail').valid).toBe(false);
    expect(form.get('password').valid).toBe(false);
    expect(form.get('confirmPassword').valid).toBe(false);
  });

  it('should validate that email and confirmEmail match', () => {
    component.registerForm.patchValue({
      email: 'test@example.com',
      confirmEmail: 'mismatch@example.com'
    });
    const errors = component.registerForm.errors || {};
    expect(errors['mismatchEmail']).toBe(true);

    component.registerForm.patchValue({
      confirmEmail: 'test@example.com'
    });
    expect(component.registerForm.errors).toBeNull();
  });

  it('should validate that password and confirmPassword match', () => {
    component.registerForm.patchValue({
      password: '123456',
      confirmPassword: '654321'
    });
    const errors = component.registerForm.errors || {};
    expect(errors['mismatchPassword']).toBe(true);

    component.registerForm.patchValue({
      confirmPassword: '123456'
    });
    expect(component.registerForm.errors).toBeNull();
  });

  it('should call authService.register and navigate on success', () => {
    const formValue = {
      firstName: 'Jan',
      lastName: 'Kowalski',
      companyName: 'Firma',
      email: 'jan@kowalski.pl',
      confirmEmail: 'jan@kowalski.pl',
      password: 'pass123',
      confirmPassword: 'pass123'
    };
    component.registerForm.setValue(formValue);

    authServiceSpy.register.mockReturnValue(of({}));
    component.register();

    expect(component.submitted).toBe(true);
    expect(authServiceSpy.register).toHaveBeenCalledWith(expect.objectContaining(formValue));

    expect(alertifySpy.success).toHaveBeenCalled();
    expect(routerSpy.navigate).toHaveBeenCalledWith(['']);
  });

  it('should show error alert on registration failure', () => {
    const formValue = {
      firstName: 'Jan',
      lastName: 'Kowalski',
      companyName: 'Firma',
      email: 'jan@kowalski.pl',
      confirmEmail: 'jan@kowalski.pl',
      password: 'pass123',
      confirmPassword: 'pass123'
    };
    component.registerForm.setValue(formValue);

    const errorMsg = 'Error during registration';
    authServiceSpy.register.mockReturnValue(throwError(() => errorMsg));
    component.register();

    expect(alertifySpy.error).toHaveBeenCalledWith(errorMsg);
    expect(routerSpy.navigate).not.toHaveBeenCalled();
  });

  it('should not submit if form is invalid', () => {
    component.registerForm.patchValue({
      firstName: '',
      lastName: '',
      email: '',
      confirmEmail: '',
      password: '',
      confirmPassword: ''
    });

    component.register();
    expect(authServiceSpy.register).not.toHaveBeenCalled();
  });
});
