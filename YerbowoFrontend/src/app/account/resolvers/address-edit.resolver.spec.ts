import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import type { Mocked } from 'vitest';
import { firstValueFrom, of, throwError, Observable } from 'rxjs';
import { AddressDetail } from '../models/addressDetail';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { AddressService } from '../services/address.service';
import { addressEditResolver } from './address-edit.resolver';

describe('addressEditResolver', () => {
  let addressService: Mocked<Pick<AddressService, 'getAddress'>>;
  let router: Mocked<Pick<Router, 'navigate'>>;
  let alertify: Mocked<Pick<AlertifyService, 'error'>>;
  let authService: { decodedToken: { sub: number } };

  const route = { params: { id: 9 } } as unknown as ActivatedRouteSnapshot;
  const state = {} as RouterStateSnapshot;

  const runResolver = () =>
    TestBed.runInInjectionContext(() => addressEditResolver(route, state)) as Observable<AddressDetail>;

  beforeEach(() => {
    addressService = { getAddress: vi.fn() };
    router = { navigate: vi.fn() };
    alertify = { error: vi.fn() };
    authService = { decodedToken: { sub: 123 } };

    TestBed.configureTestingModule({
      providers: [
        { provide: AddressService, useValue: addressService },
        { provide: Router, useValue: router },
        { provide: AlertifyService, useValue: alertify },
        { provide: AuthService, useValue: authService }
      ]
    });
  });

  it('should return the address for the current user', async () => {
    const address = { id: 9 } as AddressDetail;
    addressService.getAddress.mockReturnValue(of(address));

    const result = await firstValueFrom(runResolver());

    expect(result).toBe(address);
    expect(addressService.getAddress).toHaveBeenCalledWith(123, 9);
  });

  it('should show an error and navigate back when loading fails', async () => {
    addressService.getAddress.mockReturnValue(throwError(() => 'error'));

    const result = await firstValueFrom(runResolver());

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/moje-konto/adresy']);
  });
});
