import { Router } from '@angular/router';
import { firstValueFrom, of, throwError } from 'rxjs';
import { AddressCard } from '../models/addressCard';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { AddressService } from '../services/address.service';
import { AddressListResolver } from './address-list.resolver';

describe('AddressListResolver', () => {
  let resolver: AddressListResolver;
  let addressService: jasmine.SpyObj<AddressService>;
  let router: jasmine.SpyObj<Router>;
  let alertify: jasmine.SpyObj<AlertifyService>;
  let authService: { decodedToken: { sub: number } };

  beforeEach(() => {
    addressService = jasmine.createSpyObj('AddressService', ['getAddresses']);
    router = jasmine.createSpyObj('Router', ['navigate']);
    alertify = jasmine.createSpyObj('AlertifyService', ['error']);
    authService = { decodedToken: { sub: 123 } };

    resolver = new AddressListResolver(addressService, router, authService as AuthService, alertify);
  });

  it('should return addresses for the current user', async () => {
    const addresses = [{ id: 1 } as AddressCard];
    addressService.getAddresses.and.returnValue(of(addresses));

    const result = await firstValueFrom(resolver.resolve());

    expect(result).toBe(addresses);
    expect(addressService.getAddresses).toHaveBeenCalledWith(123);
  });

  it('should show an error and return null when loading fails', async () => {
    addressService.getAddresses.and.returnValue(throwError(() => 'error'));

    const result = await firstValueFrom(resolver.resolve());

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).not.toHaveBeenCalled();
  });
});
