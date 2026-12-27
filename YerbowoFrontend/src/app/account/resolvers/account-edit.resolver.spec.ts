import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import type { Mocked } from 'vitest';
import { firstValueFrom, of, throwError, Observable } from 'rxjs';
import { User } from '../../shared/models/user';
import { AuthService } from '../../auth/services/auth.service';
import { AlertifyService } from '../../core/services/alertify.service';
import { UserService } from '../services/user.service';
import { accountEditResolver } from './account-edit.resolver';

describe('accountEditResolver', () => {
  let userService: Mocked<Pick<UserService, 'getUser'>>;
  let router: Mocked<Pick<Router, 'navigate'>>;
  let alertify: Mocked<Pick<AlertifyService, 'error'>>;
  let authService: { decodedToken: { sub: number } | null };

  const route = {} as ActivatedRouteSnapshot;
  const state = {} as RouterStateSnapshot;

  const runResolver = () =>
    TestBed.runInInjectionContext(() => accountEditResolver(route, state)) as Observable<User>;

  beforeEach(() => {
    userService = { getUser: vi.fn() };
    router = { navigate: vi.fn() };
    alertify = { error: vi.fn() };
    authService = { decodedToken: { sub: 123 } };

    TestBed.configureTestingModule({
      providers: [
        { provide: UserService, useValue: userService },
        { provide: Router, useValue: router },
        { provide: AlertifyService, useValue: alertify },
        { provide: AuthService, useValue: authService }
      ]
    });
  });

  it('should return the current user', async () => {
    const user = { id: 123 } as User;
    userService.getUser.mockReturnValue(of(user));

    const result = await firstValueFrom(runResolver());

    expect(result).toBe(user);
    expect(userService.getUser).toHaveBeenCalledWith(123);
  });

  it('should navigate to login when the token is missing', async () => {
    authService.decodedToken = null;

    const result = await firstValueFrom(runResolver());

    expect(result).toBeNull();
    expect(router.navigate).toHaveBeenCalledWith(['/auth/logowanie']);
    expect(userService.getUser).not.toHaveBeenCalled();
  });

  it('should show an error and navigate back when loading fails', async () => {
    userService.getUser.mockReturnValue(throwError(() => 'error'));

    const result = await firstValueFrom(runResolver());

    expect(result).toBeNull();
    expect(alertify.error).toHaveBeenCalledWith('Błąd podczas pobrania danych');
    expect(router.navigate).toHaveBeenCalledWith(['/moje-konto']);
  });
});
