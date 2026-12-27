import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter, RouterModule } from '@angular/router';
import { NavComponent } from './nav.component';
import { AuthService } from 'src/app/auth/services/auth.service';
import { SocialAuthService } from '@abacritt/angularx-social-login';

describe('NavComponent', () => {
  let component: NavComponent;
  let fixture: ComponentFixture<NavComponent>;

  let authServiceMock: any;
  let routerMock: Router;
  let socialAuthServiceMock: any;

  beforeEach(async () => {
    authServiceMock = {
      isLoggedIn: vi.fn(),
      signOut: vi.fn(),
      photoUrl: 'test-photo.jpg',
      decodedToken: { unique_name: 'testuser@example.com' }
    };

    socialAuthServiceMock = {
      signOut: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [RouterModule, NavComponent],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: authServiceMock },
        { provide: SocialAuthService, useValue: socialAuthServiceMock },
      ],
    }).compileComponents();

    routerMock = TestBed.inject(Router);
    vi.spyOn(routerMock, 'navigate').mockResolvedValue(true);
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(NavComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the nav component', () => {
    expect(component).toBeTruthy();
  });

  describe('isLoggedIn', () => {
    it('should return true if authService.isLoggedIn returns true', () => {
      authServiceMock.isLoggedIn.mockReturnValue(true);
      expect(component.isLoggedIn()).toBe(true);
      expect(authServiceMock.isLoggedIn).toHaveBeenCalled();
    });

    it('should return false if authService.isLoggedIn returns false', () => {
      authServiceMock.isLoggedIn.mockReturnValue(false);
      expect(component.isLoggedIn()).toBe(false);
      expect(authServiceMock.isLoggedIn).toHaveBeenCalled();
    });
  });

  describe('logout', () => {
    it('should call signOut on authService and socialAuthService and navigate to root', () => {
      component.logout();

      expect(authServiceMock.signOut).toHaveBeenCalled();
      expect(socialAuthServiceMock.signOut).toHaveBeenCalled();
      expect(routerMock.navigate).toHaveBeenCalledWith(['/']);
    });
  });
});
