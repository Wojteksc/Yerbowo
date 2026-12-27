import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { AddressService } from '../services/address.service';
import { AddressDetail } from '../models/addressDetail';

export const addressEditResolver: ResolveFn<AddressDetail> = (route): Observable<AddressDetail> => {
  const addressService = inject(AddressService);
  const authService = inject(AuthService);
  const router = inject(Router);
  const alertify = inject(AlertifyService);

  return addressService.getAddress(authService.decodedToken.sub, route.params['id']).pipe(
    catchError(() => {
      alertify.error('Błąd podczas pobrania danych');
      router.navigate(['/moje-konto/adresy']);
      return of(null);
    })
  );
};
