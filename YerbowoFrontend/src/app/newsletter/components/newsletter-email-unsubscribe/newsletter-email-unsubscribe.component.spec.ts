import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NewsletterEmailUnsubscribeComponent } from './newsletter-email-unsubscribe.component';
import { NewsletterService } from 'src/app/newsletter/services/newsletter.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { ActivatedRoute, Router } from '@angular/router';
import { of, throwError, Subject } from 'rxjs';
import type { Mocked } from 'vitest';

describe('NewsletterEmailUnsubscribeComponent', () => {
  let component: NewsletterEmailUnsubscribeComponent;
  let fixture: ComponentFixture<NewsletterEmailUnsubscribeComponent>;
  let newsletterServiceSpy: Mocked<Pick<NewsletterService, 'unsubscribe'>>;
  let alertifyServiceSpy: Mocked<Pick<AlertifyService, 'success' | 'error'>>;
  let routerSpy: Mocked<Pick<Router, 'navigate'>>;
  let queryParamsSubject: Subject<any>;

  beforeEach(async () => {
    newsletterServiceSpy = { unsubscribe: vi.fn() };
    alertifyServiceSpy = { success: vi.fn(), error: vi.fn() };
    routerSpy = { navigate: vi.fn() };
    queryParamsSubject = new Subject();

    await TestBed.configureTestingModule({
      imports: [NewsletterEmailUnsubscribeComponent],
      providers: [
        { provide: NewsletterService, useValue: newsletterServiceSpy },
        { provide: AlertifyService, useValue: alertifyServiceSpy },
        { provide: Router, useValue: routerSpy },
        { provide: ActivatedRoute, useValue: { queryParams: queryParamsSubject.asObservable() } }
      ],
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(NewsletterEmailUnsubscribeComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should unsubscribe and navigate on successful unsubscription', () => {
    const email = 'test@example.com';
    const token = 'abc123';
    newsletterServiceSpy.unsubscribe.mockReturnValue(of({}));

    fixture.detectChanges();

    queryParamsSubject.next({ email, token });

    expect(newsletterServiceSpy.unsubscribe).toHaveBeenCalledWith({ email, token });
    expect(alertifyServiceSpy.success).toHaveBeenCalledWith('Pomyślnie usunięto adres e-mail z listy subskrybentów.', 0);
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/']);
  });

  it('should show error and navigate on unsubscription failure', () => {
    const email = 'test@example.com';
    const token = 'abc123';
    const errorMsg = 'Unsubscribe error';
    newsletterServiceSpy.unsubscribe.mockReturnValue(throwError(() => errorMsg));

    fixture.detectChanges();

    queryParamsSubject.next({ email, token });

    expect(newsletterServiceSpy.unsubscribe).toHaveBeenCalledWith({ email, token });
    expect(alertifyServiceSpy.error).toHaveBeenCalledWith(errorMsg);
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/']);
  });

  it('should show error and navigate if missing email or token', () => {
    fixture.detectChanges();

    queryParamsSubject.next({ email: 'test@example.com' });

    expect(alertifyServiceSpy.error).toHaveBeenCalledWith('Brak wymaganych parametrów do wypisania z newslettera.');
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/']);

    alertifyServiceSpy.error.mockClear();
    routerSpy.navigate.mockClear();

    queryParamsSubject.next({ token: 'abc123' });

    expect(alertifyServiceSpy.error).toHaveBeenCalledWith('Brak wymaganych parametrów do wypisania z newslettera.');
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/']);
  });
});
