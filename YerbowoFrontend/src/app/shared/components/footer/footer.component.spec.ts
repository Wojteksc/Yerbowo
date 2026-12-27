import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FooterComponent } from './footer.component';
import { ReactiveFormsModule } from '@angular/forms';
import { provideRouter, RouterModule } from '@angular/router';
import { NewsletterService } from 'src/app/newsletter/services/newsletter.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { of, throwError } from 'rxjs';
import type { Mocked } from 'vitest';

describe('FooterComponent', () => {
  let component: FooterComponent;
  let fixture: ComponentFixture<FooterComponent>;
  let newsletterServiceSpy: Mocked<Pick<NewsletterService, 'invite'>>;
  let alertifyServiceSpy: Mocked<Pick<AlertifyService, 'success' | 'error'>>;

  beforeEach(async () => {
    const newsletterSpy = { invite: vi.fn() };
    const alertifySpy = { success: vi.fn(), error: vi.fn() };

    await TestBed.configureTestingModule({
      imports: [ReactiveFormsModule, RouterModule, FooterComponent],
      providers: [
        provideRouter([]),
        { provide: NewsletterService, useValue: newsletterSpy },
        { provide: AlertifyService, useValue: alertifySpy },
      ],
    }).compileComponents();

    newsletterServiceSpy = TestBed.inject(NewsletterService) as unknown as Mocked<Pick<NewsletterService, 'invite'>>;
    alertifyServiceSpy = TestBed.inject(AlertifyService) as unknown as Mocked<Pick<AlertifyService, 'success' | 'error'>>;
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(FooterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the FooterComponent', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize newsletterForm with email control', () => {
    expect(component.newsletterForm.contains('email')).toBe(true);
    expect(component.f.email.valid).toBe(false);
  });

  it('should mark email invalid when empty', () => {
    component.f.email.setValue('');
    expect(component.f.email.invalid).toBe(true);
    expect(component.f.email.errors?.['required']).toBeTruthy();
  });

  it('should mark email invalid with wrong format', () => {
    component.f.email.setValue('invalidemail');
    expect(component.f.email.invalid).toBe(true);
    expect(component.f.email.errors?.['email']).toBeTruthy();
  });

  it('should mark email valid with correct format', () => {
    component.f.email.setValue('test@example.com');
    expect(component.f.email.valid).toBe(true);
  });

  it('should call invite and alert success on valid form submission', () => {
    const testEmail = 'test@example.com';
    component.f.email.setValue(testEmail);
    newsletterServiceSpy.invite.mockReturnValue(of('Zaproszenie wysłane'));
    
    component.invite();

    expect(newsletterServiceSpy.invite).toHaveBeenCalledWith(testEmail);
    expect(alertifyServiceSpy.success).toHaveBeenCalledWith('Zaproszenie wysłane');
  });

  it('should not call invite if form invalid', () => {
    component.f.email.setValue('');
    component.invite();
    expect(newsletterServiceSpy.invite).not.toHaveBeenCalled();
  });

  it('should alert error when invite fails', () => {
    const testEmail = 'test@example.com';
    component.f.email.setValue(testEmail);
    const errorMsg = 'Błąd zaproszenia';
    newsletterServiceSpy.invite.mockReturnValue(throwError(() => errorMsg));

    component.invite();

    expect(alertifyServiceSpy.error).toHaveBeenCalledWith(errorMsg);
  });

  it('should react to media query changes and remove the listener on destroy', () => {
    const listeners: Array<(event: MediaQueryListEvent) => void> = [];
    const removeEventListenerSpy = vi.fn();
    const mediaQueryMock = {
      matches: true,
      addEventListener: (_: string, listener: (event: MediaQueryListEvent) => void) => {
        listeners.push(listener);
      },
      removeEventListener: removeEventListenerSpy,
    } as unknown as MediaQueryList;
    vi.spyOn(window, 'matchMedia').mockReturnValue(mediaQueryMock);

    const mobileFixture = TestBed.createComponent(FooterComponent);
    mobileFixture.detectChanges();

    expect(mobileFixture.componentInstance.isMobile).toBe(true);
    expect(listeners.length).toBe(1);

    listeners[0]({ matches: false } as MediaQueryListEvent);
    expect(mobileFixture.componentInstance.isMobile).toBe(false);

    mobileFixture.destroy();
    expect(removeEventListenerSpy).toHaveBeenCalled();
  });

  it('should toggle footer sections only in mobile layout', () => {
    component.isMobile = false;
    component.toggleSection('shop');
    expect(component.isSectionOpen('shop')).toBe(true);

    component.isMobile = true;
    expect(component.isSectionOpen('shop')).toBe(false);

    component.toggleSection('shop');
    expect(component.isSectionOpen('shop')).toBe(true);

    component.toggleSection('shop');
    expect(component.isSectionOpen('shop')).toBe(false);
  });

  it('should render the current copyright year', () => {
    const footerBottom = fixture.nativeElement.querySelector('.footer-bottom') as HTMLElement;

    expect(footerBottom.textContent).toContain('Copyright \u00a9 2027');
  });

  it('should handle missing matchMedia during initialization and destruction', () => {
    const originalMatchMedia = window.matchMedia;
    Object.defineProperty(window, 'matchMedia', {
      configurable: true,
      writable: true,
      value: undefined
    });

    try {
      const noMediaFixture = TestBed.createComponent(FooterComponent);
      expect(() => noMediaFixture.detectChanges()).not.toThrow();
      expect(noMediaFixture.componentInstance.isMobile).toBe(false);
      expect(() => noMediaFixture.destroy()).not.toThrow();
    } finally {
      Object.defineProperty(window, 'matchMedia', {
        configurable: true,
        writable: true,
        value: originalMatchMedia
      });
    }
  });
});
