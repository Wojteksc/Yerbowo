import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AddressAddComponent } from './address-add.component';
import { UntypedFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { AddressService } from 'src/app/account/services/address.service';
import { AuthService } from 'src/app/auth/services/auth.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { Router, provideRouter, RouterModule } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AccountTabsComponent } from '../account-tabs/account-tabs.component';
import type { Mock, Mocked } from 'vitest';

describe('AddressAddComponent', () => {
  let component: AddressAddComponent;
  let fixture: ComponentFixture<AddressAddComponent>;
  let addressServiceSpy: Mocked<Pick<AddressService, 'createAddress'>>;
  let alertifySpy: Mocked<Pick<AlertifyService, 'success' | 'error'>>;
  let router: Router;
  let navigateSpy: Mock;

  const authServiceMock = { decodedToken: { sub: 123 } } as AuthService;

  beforeEach(async () => {
    const addressServiceMock = { createAddress: vi.fn() };
    const alertifyServiceMock = { success: vi.fn(), error: vi.fn() };

    await TestBed.configureTestingModule({
      imports: [RouterModule, ReactiveFormsModule, AddressAddComponent, AccountTabsComponent],
      providers: [
        provideRouter([]),
        UntypedFormBuilder,
        { provide: AddressService, useValue: addressServiceMock },
        { provide: AuthService, useValue: authServiceMock },
        { provide: AlertifyService, useValue: alertifyServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AddressAddComponent);
    component = fixture.componentInstance;
    addressServiceSpy = TestBed.inject(AddressService) as unknown as Mocked<Pick<AddressService, 'createAddress'>>;
    alertifySpy = TestBed.inject(AlertifyService) as unknown as Mocked<Pick<AlertifyService, 'success' | 'error'>>;
    router = TestBed.inject(Router);
    navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    fixture.detectChanges();
  });

  it('should create form with default values', () => {
    expect(component.addressAddForm).toBeTruthy();
    expect(component.f.alias.value).toBe('');
    expect(component.f.firstName.value).toBe('');
    expect(component.f.userId.value).toBe(123);
  });

  it('should mark form as invalid when required fields are empty', () => {
    component.addressAddForm.patchValue({
      alias: '',
      firstName: '',
      lastName: '',
      street: '',
      buildingNumber: '',
      place: '',
      postCode: '',
      phone: '',
      email: ''
    });
    expect(component.addressAddForm.valid).toBe(false);
  });

  it('should call createAddress on valid form submission and navigate', () => {
    const addressData = {
      userId: 123,
      alias: 'dom',
      firstName: 'Jan',
      lastName: 'Kowalski',
      street: 'Mickiewicza',
      buildingNumber: '12',
      apartmentNumber: '5',
      place: 'Warszawa',
      postCode: '00-001',
      phone: '123456789',
      email: 'jan@example.com',
      nip: '1234567890',
      company: 'Firma'
    };

    component.addressAddForm.setValue(addressData);

    addressServiceSpy.createAddress.mockReturnValue(of(null));

    component.createAddress();

    expect(component.submitted).toBe(true);
    expect(addressServiceSpy.createAddress).toHaveBeenCalledWith(123, expect.objectContaining({
      alias: 'dom',
      firstName: 'Jan',
      lastName: 'Kowalski',
      street: 'Mickiewicza',
      buildingNumber: '12',
      apartmentNumber: '5',
      place: 'Warszawa',
      postCode: '00-001',
      phone: '123456789',
      email: 'jan@example.com',
      nip: '1234567890',
      company: 'Firma'
    }));
    expect(alertifySpy.success).toHaveBeenCalledWith('Pomyślnie utworzono adres.');
    expect(navigateSpy).toHaveBeenCalledWith(['/moje-konto/adresy']);
  });

  it('should call alertify.error on service error', () => {
    component.addressAddForm.setValue({
      userId: 123,
      alias: 'dom',
      firstName: 'Jan',
      lastName: 'Kowalski',
      street: 'Mickiewicza',
      buildingNumber: '12',
      apartmentNumber: '5',
      place: 'Warszawa',
      postCode: '00-001',
      phone: '123456789',
      email: 'jan@example.com',
      nip: '1234567890',
      company: 'Firma'
    });

    const errorResponse = 'Błąd serwera';

    addressServiceSpy.createAddress.mockReturnValue(throwError(() => errorResponse));

    component.createAddress();

    expect(alertifySpy.error).toHaveBeenCalledWith(errorResponse);
    expect(navigateSpy).not.toHaveBeenCalled();
  });

  it('should not submit if form is invalid', () => {
    component.addressAddForm.patchValue({
      alias: '',
      firstName: '',
      lastName: '',
      street: '',
      buildingNumber: '',
      place: '',
      postCode: '',
      phone: '',
      email: ''
    });

    component.createAddress();

    expect(component.submitted).toBe(true);
    expect(addressServiceSpy.createAddress).not.toHaveBeenCalled();
    expect(alertifySpy.success).not.toHaveBeenCalled();
    expect(navigateSpy).not.toHaveBeenCalled();
  });
});
