import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router, RouterModule } from '@angular/router';
import { SearchComponent } from './search.component';
import { DataService } from 'src/app/core/services/data.service';
import { MenuStateService } from 'src/app/shared/services/menu-state.service';
import { BehaviorSubject, of, Subject, throwError } from 'rxjs';
import { ProductService } from 'src/app/products/services/product.service';
import { By } from '@angular/platform-browser';

describe('SearchComponent', () => {
  let component: SearchComponent;
  let fixture: ComponentFixture<SearchComponent>;
  let dataServiceMock: any;
  let cartTotalSubject: BehaviorSubject<number>;
  const getProducts = vi.fn();
  const pipore = {
    id: 1, name: 'PIPORE TERERE 500G', categorySlug: 'yerba-mate', subcategorySlug: 'klasyczne',
    slug: 'pipore-terere-500g', image: 'pipore-terere.jpg'
  };

  beforeEach(async () => {
    getProducts.mockReset().mockReturnValue(of({ result: [pipore] }));
    cartTotalSubject = new BehaviorSubject<number>(0);

    dataServiceMock = {
      cartTotal$: cartTotalSubject.asObservable()
    };

    await TestBed.configureTestingModule({
      imports: [RouterModule, SearchComponent],
      providers: [
        provideRouter([]),
        { provide: ProductService, useValue: { getProducts } },
        { provide: DataService, useValue: dataServiceMock }
      ]
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(SearchComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  describe('product suggestions', () => {
    let input: HTMLInputElement;

    beforeEach(async () => {
      await fixture.whenStable();
      vi.useFakeTimers();
      input = fixture.nativeElement.querySelector('input');
    });

    afterEach(() => vi.useRealTimers());

    async function type(value: string, delay = 250) {
      input.value = value;
      input.dispatchEvent(new Event('input'));
      await vi.advanceTimersByTimeAsync(delay);
      fixture.detectChanges();
    }

    it('should wait for three characters, debounce typing and open the clicked product', async () => {
      const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
      await type(' Pi ');
      await type('Pip', 150);
      expect(getProducts).not.toHaveBeenCalled();
      await type('Pipo');
      expect(getProducts).toHaveBeenCalledExactlyOnceWith(1, 10, undefined, undefined, 'Pipo');
      const option = fixture.nativeElement.querySelector('[role="option"]');
      expect(option.textContent).toContain(pipore.name);
      expect(option.querySelector('img').src).toContain('/assets/images/products/yerba/pipore-terere.jpg');
      option.click();
      expect(navigate).toHaveBeenCalledWith(['/sklep', 'yerba-mate', 'klasyczne', pipore.slug]);
      expect(component.suggestions()).toBeNull();
    });

    it('should cancel stale requests and close on escape, blur or fewer than three characters', async () => {
      const pending = new Subject<unknown>();
      getProducts.mockReturnValueOnce(pending);
      await type('Pip');
      expect(pending.observed).toBe(true);
      await type('Pi', 0);
      expect(pending.observed).toBe(false);
      await type('Pip');
      input.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
      expect(component.suggestions()).toBeNull();
      await type('Pipo');
      input.dispatchEvent(new Event('blur'));
      expect(component.suggestions()).toBeNull();
    });

    it('should cap the list and open the selected result on submit', async () => {
      const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
      getProducts.mockReturnValueOnce(of({
        result: Array.from({ length: 11 }, (_, id) => ({ ...pipore, id, slug: 'pipore-' + id }))
      }));
      input.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowDown' }));
      await type('Pip');
      const options = fixture.nativeElement.querySelectorAll('[role="option"]');
      expect(options).toHaveLength(10);
      options.forEach((option: HTMLElement) => option.scrollIntoView = vi.fn());
      input.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowUp' }));
      expect(component.activeIndex).toBe(9);
      input.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowDown' }));
      expect(component.activeIndex).toBe(0);
      fixture.nativeElement.querySelector('form').dispatchEvent(new Event('submit'));
      expect(navigate).toHaveBeenCalledWith(['/sklep', 'yerba-mate', 'klasyczne', 'pipore-0']);
    });

    it('should keep results when only whitespace changes and reload on refocus', async () => {
      await type('Pipo');
      await type('  Pipo ');
      expect(getProducts).toHaveBeenCalledTimes(1);
      expect(fixture.nativeElement.querySelector('[role="option"]').textContent).toContain(pipore.name);
      input.dispatchEvent(new Event('blur'));
      input.dispatchEvent(new Event('focus'));
      await vi.advanceTimersByTimeAsync(250);
      expect(getProducts).toHaveBeenCalledTimes(2);
      expect(component.suggestions()).toEqual([pipore]);
    });

    it('should recover from an error and show an empty result message', async () => {
      getProducts.mockReturnValueOnce(throwError(() => new Error())).mockReturnValueOnce(of({ result: [] }));
      await type('abc');
      expect(component.suggestions()).toBeNull();
      expect(fixture.nativeElement.querySelector('[role="status"]').textContent).toContain('Nie udało się pobrać podpowiedzi');
      await type('ab', 0);
      expect(fixture.nativeElement.querySelector('[role="status"]')).toBeNull();
      await type('abcd');
      expect(fixture.nativeElement.querySelector('[role="status"]').textContent).toContain('Nie znaleziono produktów');
    });
  });

  it('should create component', () => {
    expect(component).toBeTruthy();
  });

  it('should subscribe to cartTotal$ and update totalCartProducts', () => {
    expect(component.totalCartProducts).toBe(0);

    cartTotalSubject.next(5);
    fixture.detectChanges();

    expect(component.totalCartProducts).toBe(5);

    cartTotalSubject.next(10);
    fixture.detectChanges();

    expect(component.totalCartProducts).toBe(10);
  });

  it('should display totalCartProducts in template', () => {
    cartTotalSubject.next(7);
    fixture.detectChanges();

    const cartText = fixture.debugElement.query(By.css('#shopping-cart span')).nativeElement.textContent;
    expect(cartText).toContain('Koszyk');

    const fullText = fixture.debugElement.query(By.css('#shopping-cart')).nativeElement.textContent;
    expect(fullText).toContain('(7)');
  });

  it('should unsubscribe on destroy', () => {
    vi.spyOn(component['subscription']!, 'unsubscribe');
    component.ngOnDestroy();
    expect(component['subscription']!.unsubscribe).toHaveBeenCalled();
  });

  it('should toggle mobile menu through MenuStateService', () => {
    const menuState = TestBed.inject(MenuStateService);
    expect(component.menuOpen).toBe(false);

    component.toggleMenu();

    expect(menuState.isOpen).toBe(true);
    expect(component.menuOpen).toBe(true);
    fixture.detectChanges();
    const button: HTMLButtonElement = fixture.nativeElement.querySelector('#nav-hamburger');
    expect(button.getAttribute('aria-expanded')).toBe('true');

    component.toggleMenu();

    expect(menuState.isOpen).toBe(false);
    expect(component.menuOpen).toBe(false);
  });

  it('should submit the trimmed phrase from the header without reloading', async () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    await fixture.whenStable();
    const input = fixture.nativeElement.querySelector('input');
    input.value = '  Amanda & mięta  ';
    input.dispatchEvent(new Event('input'));
    const event = new Event('submit', { cancelable: true });
    fixture.nativeElement.querySelector('form').dispatchEvent(event);

    expect(event.defaultPrevented).toBe(true);
    expect(navigate).toHaveBeenCalledWith(['/sklep/szukaj'], { queryParams: { search: 'Amanda & mięta' } });
  });

  it('should ignore blank searches', () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate');
    component.search = '   ';
    component.onSearch();
    expect(navigate).not.toHaveBeenCalled();
  });
});
