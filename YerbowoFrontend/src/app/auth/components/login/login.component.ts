import { Component, ElementRef, HostListener, OnInit, AfterViewInit, OnDestroy, ViewChild, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { AuthService } from 'src/app/auth/services/auth.service';
import { Router } from '@angular/router';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { FacebookLoginProvider, GoogleLoginProvider, SocialAuthService, SocialUser } from '@abacritt/angularx-social-login';
import { filter, firstValueFrom, Subject, switchMap, take, takeUntil } from 'rxjs';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';

interface GoogleIdentityServices {
  accounts: {
    id: {
      renderButton(
        element: HTMLElement,
        options: {
          type: string;
          size: string;
          text: string;
          shape: string;
          theme: string;
          logo_alignment: string;
          width: number;
        }
      ): void;
    };
  };
}

declare global {
  interface Window {
    google?: GoogleIdentityServices;
  }
}

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['../../../shared/styles/form-center.css', './login.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [
    ReactiveFormsModule,
    FormsModule,
  ],
})
export class LoginComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('socialLogin', { static: true }) socialLogin?: ElementRef<HTMLElement>;
  @ViewChild('googleSignInButton', { static: true }) googleSignInButton?: ElementRef<HTMLElement>;
  googleButtonWidth = 400;
  model = { email: '', password: '' };
  private destroy$ = new Subject<void>();
  private googleReady = false;

  constructor(
    private authService: AuthService,
    private router: Router,
    private alertify: AlertifyService,
    private socialAuthService: SocialAuthService
  ) {}

  ngOnInit(): void {
    this.updateGoogleButtonWidth();
    this.listenToGoogleLogin();
  }

  ngAfterViewInit(): void {
    this.socialAuthService.initState
      .pipe(take(1), takeUntil(this.destroy$))
      .subscribe(() => {
        this.updateGoogleButtonWidth();
        this.googleReady = true;
        this.renderGoogleButton();
      });
  }

  @HostListener('window:resize')
  onWindowResize(): void {
    this.updateGoogleButtonWidth();
  }

  private updateGoogleButtonWidth(): void {
    const containerWidth = this.socialLogin?.nativeElement.clientWidth;
    if (!containerWidth) {
      return;
    }
    const width = Math.min(400, Math.max(200, Math.floor(containerWidth)));
    if (width === this.googleButtonWidth) {
      return;
    }
    this.googleButtonWidth = width;
    if (this.googleReady) {
      this.renderGoogleButton();
    }
  }

  private renderGoogleButton(): void {
    const google = window.google;
    const container = this.googleSignInButton?.nativeElement;
    if (!google?.accounts?.id || !container) {
      return;
    }
    container.innerHTML = '';
    google.accounts.id.renderButton(container, {
      type: 'standard',
      size: 'large',
      text: 'signin_with',
      shape: 'rectangular',
      theme: 'filled_blue',
      logo_alignment: 'left',
      width: this.googleButtonWidth
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  signIn(): void {
    this.authService.login(this.model)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => this.handleLoginSuccess(),
        error: (err) => this.handleLoginError(err)
      });
  }

  private listenToGoogleLogin(): void {
    this.socialAuthService.authState
      .pipe(
        filter((user: SocialUser | null) => !!user && user.provider === GoogleLoginProvider.PROVIDER_ID),
        switchMap(user => this.authService.loginWithSocial(user!)),
        takeUntil(this.destroy$)
      )
      .subscribe({
        next: () => this.handleLoginSuccess(),
        error: (err) => this.handleLoginError(err)
      });
  }

  async signInWithFB(): Promise<void> {
    try {
      const response = await this.socialAuthService.signIn(FacebookLoginProvider.PROVIDER_ID);
      await firstValueFrom(this.authService.loginWithSocial(response).pipe(takeUntil(this.destroy$)));
      this.handleLoginSuccess();
    } catch {
      this.handleLoginError('Błąd podczas logowania przez Facebook');
    }
  }

  private handleLoginSuccess(): void {
    this.alertify.success('Pomyślnie zalogowano');
    this.router.navigate(['']);
  }

  private handleLoginError(message: string): void {
    this.alertify.error(message);
  }
}
