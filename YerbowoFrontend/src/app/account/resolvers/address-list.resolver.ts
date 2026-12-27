import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AlertifyService } from '../../core/services/alertify.service';
import { AddressCard } from '../models/addressCard';
import { AddressService } from '../services/address.service';
import { AuthService } from '../../auth/services/auth.service';

export const addressListResolver: ResolveFn<AddressCard[]> = (): Observable<AddressCard[]> => {
  const addressService = inject(AddressService);
  const authService = inject(AuthService);
  const alertify = inject(AlertifyService);

  return addressService.getAddresses(authService.decodedToken.sub).pipe(
    catchError(() => {
      alertify.error('Błąd podczas pobrania danych');
      return of(null);
    })
  );
};
