import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LoginComponent } from './login.component';
import { AuthService } from 'src/app/auth/services/auth.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { SocialAuthService } from '@abacritt/angularx-social-login';
import { Router } from '@angular/router';
import { of, throwError, Subject } from 'rxjs';
import { FormsModule } from '@angular/forms';

describe('LoginComponent', () => {
  let component: LoginComponent;
  let fixture: ComponentFixture<LoginComponent>;
  let authServiceMock: any;
  let alertifyMock: any;
  let routerMock: any;
  let socialAuthServiceMock: any;
  type RenderButton = NonNullable<Window['google']>['accounts']['id']['renderButton'];
  let renderGoogleButtonMock: ReturnType<typeof vi.fn<RenderButton>>;
  let originalGoogle: Window['google'];

  beforeEach(async () => {
    originalGoogle = window.google;
    renderGoogleButtonMock = vi.fn<RenderButton>();
    window.google = {
      accounts: {
        id: {
          renderButton: renderGoogleButtonMock
        }
      }
    };

    authServiceMock = {
      login: vi.fn().mockReturnValue(of(void 0)),
      loginWithSocial: vi.fn().mockReturnValue(of(void 0))
    };

    alertifyMock = {
      success: vi.fn(),
      error: vi.fn()
    };

    routerMock = {
      navigate: vi.fn()
    };

    socialAuthServiceMock = {
      authState: new Subject(),
      initState: of(true),
      signIn: vi.fn().mockResolvedValue({ provider: 'FACEBOOK', email: 'fb@example.com' })
    };

    await TestBed.configureTestingModule({
      imports: [FormsModule, LoginComponent],
      providers: [
        { provide: AuthService, useValue: authServiceMock },
        { provide: AlertifyService, useValue: alertifyMock },
        { provide: Router, useValue: routerMock },
        { provide: SocialAuthService, useValue: socialAuthServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    window.google = originalGoogle;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should render the Google sign-in button when Google Identity Services is available', () => {
    expect(renderGoogleButtonMock).toHaveBeenCalledWith(
      component.googleSignInButton?.nativeElement,
      {
        type: 'standard',
        size: 'large',
        text: 'signin_with',
        shape: 'rectangular',
        theme: 'filled_blue',
        logo_alignment: 'left',
        width: component.googleButtonWidth
      }
    );
  });

  it('should skip Google button rendering when Google Identity Services is unavailable', () => {
    window.google = undefined;
    renderGoogleButtonMock.mockClear();
    const newFixture = TestBed.createComponent(LoginComponent);

    expect(() => newFixture.detectChanges()).not.toThrow();
    expect(renderGoogleButtonMock).not.toHaveBeenCalled();
    newFixture.destroy();
  });

  it('should recalculate Google button width on window resize', () => {
    const container = component.socialLogin!.nativeElement;
    Object.defineProperty(container, 'clientWidth', { configurable: true, value: 320 });
    renderGoogleButtonMock.mockClear();

    component.onWindowResize();

    expect(component.googleButtonWidth).toBe(320);
    expect(renderGoogleButtonMock).toHaveBeenCalledWith(
      component.googleSignInButton?.nativeElement,
      expect.objectContaining({ width: 320 })
    );
  });

  it('should clamp Google button width between 200 and 400 pixels', () => {
    const container = component.socialLogin!.nativeElement;

    Object.defineProperty(container, 'clientWidth', { configurable: true, value: 100 });
    component.onWindowResize();
    expect(component.googleButtonWidth).toBe(200);

    Object.defineProperty(container, 'clientWidth', { configurable: true, value: 800 });
    component.onWindowResize();
    expect(component.googleButtonWidth).toBe(400);
  });

  it('should not re-render the Google button when the width does not change', () => {
    const container = component.socialLogin!.nativeElement;
    Object.defineProperty(container, 'clientWidth', { configurable: true, value: 400 });
    renderGoogleButtonMock.mockClear();

    component.onWindowResize();

    expect(renderGoogleButtonMock).not.toHaveBeenCalled();
  });

  it('should recalculate Google button width when the window emits resize', () => {
    const container = component.socialLogin!.nativeElement;
    Object.defineProperty(container, 'clientWidth', { configurable: true, value: 300 });
    renderGoogleButtonMock.mockClear();

    window.dispatchEvent(new Event('resize'));

    expect(component.googleButtonWidth).toBe(300);
    expect(renderGoogleButtonMock).toHaveBeenCalledWith(
      component.googleSignInButton?.nativeElement,
      expect.objectContaining({ width: 300 })
    );
  });

  it('should not render the Google button before initialization completes', () => {
    socialAuthServiceMock.initState = new Subject<boolean>();
    const newFixture = TestBed.createComponent(LoginComponent);
    const newComponent = newFixture.componentInstance;
    const container = newComponent.socialLogin!.nativeElement;
    Object.defineProperty(container, 'clientWidth', { configurable: true, value: 320 });
    renderGoogleButtonMock.mockClear();

    newFixture.detectChanges();

    expect(newComponent.googleButtonWidth).toBe(320);
    expect(renderGoogleButtonMock).not.toHaveBeenCalled();

    socialAuthServiceMock.initState.next(true);

    expect(renderGoogleButtonMock).toHaveBeenCalledWith(
      newComponent.googleSignInButton?.nativeElement,
      expect.objectContaining({ width: 320 })
    );
    newFixture.destroy();
  });

  it('should call AuthService.login and navigate on success', () => {
    component.model = { email: 'test@example.com', password: '1234' };
    component.signIn();

    expect(authServiceMock.login).toHaveBeenCalledWith(component.model);
    expect(alertifyMock.success).toHaveBeenCalledWith('Pomyślnie zalogowano');
    expect(routerMock.navigate).toHaveBeenCalledWith(['']);
  });

  it('should handle login error', () => {
    authServiceMock.login.mockReturnValue(throwError(() => 'Błąd logowania'));
    component.model = { email: 'test@example.com', password: '1234' };
    component.signIn();

    expect(alertifyMock.error).toHaveBeenCalledWith('Błąd logowania');
  });

  it('should call loginWithSocial on Facebook login success', async () => {
    await component.signInWithFB();
    expect(authServiceMock.loginWithSocial).toHaveBeenCalled();
    expect(alertifyMock.success).toHaveBeenCalledWith('Pomyślnie zalogowano');
    expect(routerMock.navigate).toHaveBeenCalledWith(['']);
  });

  it('should handle Facebook login failure', async () => {
    socialAuthServiceMock.signIn.mockRejectedValue('FB Error');
    await component.signInWithFB();
    expect(alertifyMock.error).toHaveBeenCalledWith('Błąd podczas logowania przez Facebook');
  });

  it('should listen to Google auth state and login', () => {
    socialAuthServiceMock.authState.next({ provider: 'GOOGLE', email: 'test@google.com' });
    expect(authServiceMock.loginWithSocial).toHaveBeenCalled();
  });

  it('should handle Google auth state login error', () => {
    authServiceMock.loginWithSocial.mockReturnValue(throwError(() => 'Błąd Google'));
    socialAuthServiceMock.authState.next({ provider: 'GOOGLE', email: 'test@google.com' });

    expect(alertifyMock.error).toHaveBeenCalledWith('Błąd Google');
  });

  it('should handle loginWithSocial failure during Facebook login', async () => {
    authServiceMock.loginWithSocial.mockReturnValue(throwError(() => 'Błąd social'));
    await component.signInWithFB();

    expect(alertifyMock.error).toHaveBeenCalledWith('Błąd podczas logowania przez Facebook');
  });
});
