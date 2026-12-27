import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AccountTabsComponent } from './account-tabs.component';
import { AuthService } from 'src/app/auth/services/auth.service';
import { provideRouter, RouterModule } from '@angular/router';
import { By } from '@angular/platform-browser';

describe('AccountTabsComponent', () => {
  let component: AccountTabsComponent;
  let fixture: ComponentFixture<AccountTabsComponent>;
  let authServiceMock: Partial<AuthService>;

  beforeEach(async () => {
    authServiceMock = {
      decodedToken: { unique_name: 'jan.kowalski@example.com' }
    };

    await TestBed.configureTestingModule({
      imports: [RouterModule, AccountTabsComponent],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: authServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AccountTabsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should extract username correctly from decodedToken', () => {
    expect(component.userName).toBe('jan.kowalski');
  });

  it('should set username to null when the token is missing', () => {
    authServiceMock.decodedToken = null;

    component.ngOnInit();

    expect(component.userName).toBeNull();
  });

  it('should display username in titlecase in template', () => {
    const h3 = fixture.nativeElement.querySelector('h3');
    expect(h3.textContent).toContain('Jan.kowalski');
  });

  it('should render all 4 account tabs with correct routerLinks and text', () => {
    const links = fixture.debugElement.queryAll(By.css('.grid-account-tabs-item'));
    expect(links.length).toBe(4);

    const expected = [
      { path: '/moje-konto/dane', text: 'Moje konto' },
      { path: '/moje-konto/zamowienia', text: 'Historia zamówień' },
      { path: '/moje-konto/adresy', text: 'Adresy' },
      { path: '/moje-konto/obserwowane', text: 'Obserwowane' }
    ];

    links.forEach((linkDe, index) => {
      const href = (linkDe.nativeElement as HTMLAnchorElement).getAttribute('href');
      expect(href).toBe(expected[index].path);
      expect(linkDe.nativeElement.textContent.trim()).toBe(expected[index].text);
    });
  });
});
