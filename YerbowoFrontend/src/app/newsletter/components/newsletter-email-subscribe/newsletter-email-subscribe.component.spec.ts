import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NewsletterEmailSubscribeComponent } from './newsletter-email-subscribe.component';
import { NewsletterService } from 'src/app/newsletter/services/newsletter.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { ActivatedRoute, Router } from '@angular/router';
import { of, throwError, Subject } from 'rxjs';
import type { Mocked } from 'vitest';

describe('NewsletterEmailSubscribeComponent', () => {
  let component: NewsletterEmailSubscribeComponent;
  let fixture: ComponentFixture<NewsletterEmailSubscribeComponent>;
  let newsletterServiceSpy: Mocked<Pick<NewsletterService, 'subscribe'>>;
  let alertifyServiceSpy: Mocked<Pick<AlertifyService, 'success' | 'error'>>;
  let routerSpy: Mocked<Pick<Router, 'navigate'>>;
  let queryParamsSubject: Subject<any>;

  beforeEach(async () => {
    newsletterServiceSpy = { subscribe: vi.fn() };
    alertifyServiceSpy = { success: vi.fn(), error: vi.fn() };
    routerSpy = { navigate: vi.fn() };
    queryParamsSubject = new Subject();

    await TestBed.configureTestingModule({
      imports: [NewsletterEmailSubscribeComponent],
      providers: [
        { provide: NewsletterService, useValue: newsletterServiceSpy },
        { provide: AlertifyService, useValue: alertifyServiceSpy },
        { provide: Router, useValue: routerSpy },
        {
          provide: ActivatedRoute,
          useValue: { queryParams: queryParamsSubject.asObservable() },
        },
      ],
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(NewsletterEmailSubscribeComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should subscribe and navigate on successful subscription', () => {
    const email = 'test@example.com';
    const token = 'abc123';
    newsletterServiceSpy.subscribe.mockReturnValue(of({}));

    fixture.detectChanges();

    queryParamsSubject.next({ email, token });

    expect(newsletterServiceSpy.subscribe).toHaveBeenCalledWith({ email, token });
    expect(alertifyServiceSpy.success).toHaveBeenCalledWith('Dziękujemy za zapisanie się do newslettera!', 0);
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/']);
  });

  it('should show error and navigate on subscription failure', () => {
    const email = 'test@example.com';
    const token = 'abc123';
    const errorMsg = 'Subscription error';
    newsletterServiceSpy.subscribe.mockReturnValue(throwError(() => errorMsg));

    fixture.detectChanges();

    queryParamsSubject.next({ email, token });

    expect(newsletterServiceSpy.subscribe).toHaveBeenCalledWith({ email, token });
    expect(alertifyServiceSpy.error).toHaveBeenCalledWith(errorMsg);
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/']);
  });

  it('should show error and navigate if missing email or token', () => {
    fixture.detectChanges();

    queryParamsSubject.next({ email: 'test@example.com' });

    expect(alertifyServiceSpy.error).toHaveBeenCalledWith('Brak wymaganych parametrów do subskrypcji.');
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/']);

    alertifyServiceSpy.error.mockClear();
    routerSpy.navigate.mockClear();

    queryParamsSubject.next({ token: 'abc123' });

    expect(alertifyServiceSpy.error).toHaveBeenCalledWith('Brak wymaganych parametrów do subskrypcji.');
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/']);
  });
});
