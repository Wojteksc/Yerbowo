import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AddressEditComponent } from './address-edit.component';
import { UntypedFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { AddressService } from 'src/app/account/services/address.service';
import { ActivatedRoute, Router, provideRouter, RouterModule } from '@angular/router';
import { AuthService } from 'src/app/auth/services/auth.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { of, throwError } from 'rxjs';
import { AccountTabsComponent } from '../account-tabs/account-tabs.component';
import type { Mock, Mocked } from 'vitest';

describe('AddressEditComponent', () => {
  let component: AddressEditComponent;
  let fixture: ComponentFixture<AddressEditComponent>;
  let addressServiceSpy: Mocked<Pick<AddressService, 'updateAddress'>>;
  let alertifySpy: Mocked<Pick<AlertifyService, 'success' | 'error'>>;
  let routerSpy: Mock;
  let authServiceStub: Partial<AuthService>;

  const mockAddress = {
    id: 1,
    userId: 123,
    alias: 'Dom',
    firstName: 'Jan',
    lastName: 'Kowalski',
    street: 'Mickiewicza',
    buildingNumber: '10',
    apartmentNumber: '5',
    place: 'Warszawa',
    postCode: '00-001',
    phone: '123456789',
    email: 'jan.kowalski@example.com',
    nip: '123-456-78-90',
    company: 'FirmaX'
  };

  beforeEach(async () => {
    addressServiceSpy = { updateAddress: vi.fn() };
    alertifySpy = { success: vi.fn(), error: vi.fn() };
    authServiceStub = {
      decodedToken: { sub: 123 }
    };

    await TestBed.configureTestingModule({
      imports: [RouterModule, ReactiveFormsModule, AddressEditComponent, AccountTabsComponent],
      providers: [
        provideRouter([]),
        UntypedFormBuilder,
        { provide: AddressService, useValue: addressServiceSpy },
        { provide: AlertifyService, useValue: alertifySpy },
        {
          provide: ActivatedRoute,
          useValue: {
            data: of({ address: mockAddress }),
            snapshot: { params: { id: mockAddress.id } }
          }
        },
        { provide: AuthService, useValue: authServiceStub }
      ]
    }).compileComponents();

    routerSpy = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(AddressEditComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize form with address data', () => {
    const form = component.addressEditForm;
    expect(form.value.alias).toBe(mockAddress.alias);
    expect(form.value.firstName).toBe(mockAddress.firstName);
    expect(form.value.lastName).toBe(mockAddress.lastName);
    expect(form.value.buildingNumber).toBe(mockAddress.buildingNumber);
  });

  it('should mark form invalid if required fields are empty', () => {
    component.addressEditForm.controls['alias'].setValue('');
    component.addressEditForm.controls['firstName'].setValue('');
    expect(component.addressEditForm.invalid).toBe(true);
  });

  it('should not call updateAddress if form is invalid', () => {
    component.submitted = false;
    component.addressEditForm.controls['alias'].setValue('');
    component.updateAddress();
    expect(addressServiceSpy.updateAddress).not.toHaveBeenCalled();
  });

  it('should call updateAddress and navigate on success', () => {
    addressServiceSpy.updateAddress.mockReturnValue(of(null));

    component.updateAddress();
    expect(component.submitted).toBe(true);
    expect(addressServiceSpy.updateAddress).toHaveBeenCalledWith(
      authServiceStub.decodedToken.sub,
      mockAddress.id,
      expect.objectContaining({ alias: mockAddress.alias })
    );

    expect(alertifySpy.success).toHaveBeenCalledWith('Pomyślnie zapisano zmiany.');
    expect(routerSpy).toHaveBeenCalledWith(['/moje-konto/adresy']);
  });

  it('should show error message if updateAddress fails', () => {
    const errorMsg = 'Błąd zapisu';
    addressServiceSpy.updateAddress.mockReturnValue(throwError(() => errorMsg));

    component.updateAddress();

    expect(alertifySpy.error).toHaveBeenCalledWith(errorMsg);
    expect(routerSpy).not.toHaveBeenCalled();
  });
});
