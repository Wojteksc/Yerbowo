import { ActivatedRouteSnapshot, Router } from '@angular/router';
import { firstValueFrom, of, throwError } from 'rxjs';
import { AddressDetail } from '../models/addressDetail';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { AddressService } from '../services/address.service';
import { AddressEditResolver } from './address-edit.resolver';

describe('AddressEditResolver', () => {
  let resolver: AddressEditResolver;
  let addressService: jasmine.SpyObj<AddressService>;
  let router: jasmine.SpyObj<Router>;
  let alertify: jasmine.SpyObj<AlertifyService>;
  let authService: { decodedToken: { sub: number } };

  const route = { params: { id: 9 } } as unknown as ActivatedRouteSnapshot;

  beforeEach(() => {
    addressService = jasmine.createSpyObj('AddressService', ['getAddress']);
    router = jasmine.createSpyObj('Router', ['navigate']);
    alertify = jasmine.createSpyObj('AlertifyService', ['error']);
    authService = { decodedToken: { sub: 123 } };

    resolver = new AddressEditResolver(addressService, authService as AuthService, router, alertify);
  });

  it('should return the address for the current user', async () => {
    const address = { id: 9 } as AddressDetail;
    addressService.getAddress.and.returnValue(of(address));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBe(address);
    expect(addressService.getAddress).toHaveBeenCalledWith(123, 9);
  });

  it('should show an error and navigate back when loading fails', async () => {
    addressService.getAddress.and.returnValue(throwError(() => 'error'));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/moje-konto/adresy']);
  });
});
