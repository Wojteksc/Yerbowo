import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AddressListComponent } from './address-list.component';
import { ActivatedRoute, provideRouter, RouterModule } from '@angular/router';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { AddressService } from 'src/app/account/services/address.service';
import { AuthService } from 'src/app/auth/services/auth.service';
import { firstValueFrom, of, throwError } from 'rxjs';
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { AccountTabsComponent } from '../account-tabs/account-tabs.component';
import type { Mocked } from 'vitest';

@Component({
  selector: 'app-address-card',
  template: '',
  imports: [RouterModule]
})
class MockAddressCardComponent {
  @Input() address: any;
  @Output() onDeleteAddress = new EventEmitter<number>();
}

describe('AddressListComponent', () => {
  let component: AddressListComponent;
  let fixture: ComponentFixture<AddressListComponent>;
  let alertifySpy: Mocked<Pick<AlertifyService, 'confirm' | 'success' | 'error'>>;
  let addressServiceSpy: Mocked<Pick<AddressService, 'getAddresses' | 'deleteAddress'>>;
  let authServiceStub: Partial<AuthService>;
  let activatedRouteStub: Partial<ActivatedRoute>;

  const mockAddresses = [
    {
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
    }
  ];

  beforeEach(async () => {
    alertifySpy = { confirm: vi.fn(), success: vi.fn(), error: vi.fn() };
    addressServiceSpy = { getAddresses: vi.fn(), deleteAddress: vi.fn() };
    authServiceStub = { decodedToken: { sub: 123 } };
    activatedRouteStub = { data: of({ addresses: mockAddresses }) };

    await TestBed.configureTestingModule({
      imports: [RouterModule, AddressListComponent, MockAddressCardComponent, AccountTabsComponent],
      providers: [
        provideRouter([]),
        { provide: AlertifyService, useValue: alertifySpy },
        { provide: AddressService, useValue: addressServiceSpy },
        { provide: AuthService, useValue: authServiceStub },
        { provide: ActivatedRoute, useValue: activatedRouteStub }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AddressListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create and load addresses from route data', async () => {
    await expect(firstValueFrom(component.addresses$)).resolves.toEqual(mockAddresses);
  });

  it('reloadAddresses should fetch addresses for current user', async () => {
    addressServiceSpy.getAddresses.mockReturnValue(of(mockAddresses));
    component.reloadAddresses();
    await expect(firstValueFrom(component.addresses$)).resolves.toEqual(mockAddresses);
    expect(addressServiceSpy.getAddresses).toHaveBeenCalledWith(authServiceStub.decodedToken.sub);
  });

  it('removeAddress should call alertify.confirm and delete address on confirm', () => {
    alertifySpy.confirm.mockImplementation((_msg, _title, okCallback) => okCallback());
    addressServiceSpy.deleteAddress.mockReturnValue(of(null));
    addressServiceSpy.getAddresses.mockReturnValue(of(mockAddresses));
    vi.spyOn(component, 'reloadAddresses').mockImplementation(() => {});

    component.removeAddress(1);

    expect(alertifySpy.confirm).toHaveBeenCalledWith('Czy chcesz usunąć ten adres?', 'Pytanie', expect.any(Function));
    expect(addressServiceSpy.deleteAddress).toHaveBeenCalledWith(authServiceStub.decodedToken.sub, 1);
    expect(alertifySpy.success).toHaveBeenCalledWith('Adres został usunięty.');
    expect(component.reloadAddresses).toHaveBeenCalled();
  });

  it('removeAddress should show error alert if delete fails', () => {
    alertifySpy.confirm.mockImplementation((_msg, _title, okCallback) => okCallback());
    addressServiceSpy.deleteAddress.mockReturnValue(throwError(() => new Error('Delete failed')));

    component.removeAddress(1);

    expect(alertifySpy.error).toHaveBeenCalledWith('Wystąpił błąd podczas usuwania adresu.');
  });
});
