import { ActivatedRouteSnapshot, Router } from '@angular/router';
import { firstValueFrom, of, throwError } from 'rxjs';
import { User } from '../../shared/models/user';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { UserService } from '../services/user.service';
import { AccountEditResolver } from './account-edit.resolver';

describe('AccountEditResolver', () => {
  let resolver: AccountEditResolver;
  let userService: jasmine.SpyObj<UserService>;
  let router: jasmine.SpyObj<Router>;
  let alertify: jasmine.SpyObj<AlertifyService>;
  let authService: { decodedToken: { sub: number } | null };

  const route = {} as ActivatedRouteSnapshot;

  beforeEach(() => {
    userService = jasmine.createSpyObj('UserService', ['getUser']);
    router = jasmine.createSpyObj('Router', ['navigate']);
    alertify = jasmine.createSpyObj('AlertifyService', ['error']);
    authService = { decodedToken: { sub: 123 } };

    resolver = new AccountEditResolver(userService, authService as AuthService, router, alertify);
  });

  it('should return the current user', async () => {
    const user = { id: 123 } as User;
    userService.getUser.and.returnValue(of(user));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBe(user);
    expect(userService.getUser).toHaveBeenCalledWith(123);
  });

  it('should navigate to login when the token is missing', async () => {
    authService.decodedToken = null;

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBeNull();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
    expect(userService.getUser).not.toHaveBeenCalled();
  });

  it('should show an error and navigate back when loading fails', async () => {
    userService.getUser.and.returnValue(throwError(() => 'error'));

    const result = await firstValueFrom(resolver.resolve(route));

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/moje-konto']);
  });
});
