import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import type { Mocked } from 'vitest';
import { AuthService } from '../services/auth.service';
import { authGuard } from './auth.guard';

describe('authGuard', () => {
  let authService: Mocked<Pick<AuthService, 'isLoggedIn'>>;
  let router: Mocked<Pick<Router, 'navigate'>>;

  const runGuard = () =>
    TestBed.runInInjectionContext(() =>
      authGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot)
    );

  beforeEach(() => {
    authService = { isLoggedIn: vi.fn() };
    router = { navigate: vi.fn() };

    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: authService },
        { provide: Router, useValue: router }
      ]
    });
  });

  it('should allow access when the user is logged in', () => {
    authService.isLoggedIn.mockReturnValue(true);

    expect(runGuard()).toBe(true);
    expect(router.navigate).not.toHaveBeenCalled();
  });

  it('should redirect home and deny access when the user is not logged in', () => {
    authService.isLoggedIn.mockReturnValue(false);

    expect(runGuard()).toBe(false);
    expect(router.navigate).toHaveBeenCalledWith(['']);
  });
});
