import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import type { Mocked } from 'vitest';
import { firstValueFrom, of, throwError, Observable } from 'rxjs';
import { AddressCard } from '../models/addressCard';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { AddressService } from '../services/address.service';
import { addressListResolver } from './address-list.resolver';

describe('addressListResolver', () => {
  let addressService: Mocked<Pick<AddressService, 'getAddresses'>>;
  let router: Mocked<Pick<Router, 'navigate'>>;
  let alertify: Mocked<Pick<AlertifyService, 'error'>>;
  let authService: { decodedToken: { sub: number } };

  const route = {} as ActivatedRouteSnapshot;
  const state = {} as RouterStateSnapshot;

  const runResolver = () =>
    TestBed.runInInjectionContext(() => addressListResolver(route, state)) as Observable<AddressCard[]>;

  beforeEach(() => {
    addressService = { getAddresses: vi.fn() };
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

  it('should return addresses for the current user', async () => {
    const addresses = [{ id: 1 } as AddressCard];
    addressService.getAddresses.mockReturnValue(of(addresses));

    const result = await firstValueFrom(runResolver());

    expect(result).toBe(addresses);
    expect(addressService.getAddresses).toHaveBeenCalledWith(123);
  });

  it('should show an error and return null when loading fails', async () => {
    addressService.getAddresses.mockReturnValue(throwError(() => 'error'));

    const result = await firstValueFrom(runResolver());

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).not.toHaveBeenCalled();
  });
});
