import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductTabsComponent } from './product-tabs.component';
import { HomeService } from 'src/app/home/services/home.service';
import { of, throwError } from 'rxjs';
import { ProductCard } from 'src/app/products/models/productCard';
import { ProductState } from 'src/app/shared/enums/productState.enum';
import { Component, Input } from '@angular/core';
import { provideRouter } from '@angular/router';

@Component({
  selector: 'app-product-card',
  template: '<div>Mock Product Card</div>'
})
class MockProductCardComponent {
  @Input() product!: ProductCard;
}

describe('ProductTabsComponent', () => {
  let component: ProductTabsComponent;
  let fixture: ComponentFixture<ProductTabsComponent>;
  let homeServiceMock: any;

  const fakeProducts: ProductCard[] = [
    {
      id: 1,
      name: 'Produkt 1',
      categorySlug: 'cat1',
      subcategorySlug: 'sub1',
      slug: 'produkt-1',
      price: 20,
      oldPrice: 25,
      state: ProductState.Bestseller,
      image: 'img1.jpg',
      createdAt: new Date()
    }
  ];

  beforeEach(async () => {
    vi.useFakeTimers({ toFake: ['setTimeout', 'clearTimeout'] });
    homeServiceMock = {
      getProducts: vi.fn().mockReturnValue(of({
        bestsellers: fakeProducts,
        news: fakeProducts,
        recommended: fakeProducts,
        promotions: fakeProducts
      }))
    };

    await TestBed.configureTestingModule({
      imports: [ProductTabsComponent, MockProductCardComponent],
      providers: [
        provideRouter([]),
        { provide: HomeService, useValue: homeServiceMock }
      ]
    }).compileComponents();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ProductTabsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create component', () => {
    expect(component).toBeTruthy();
  });

  it('should call homeService.getProducts on init and populate arrays', () => {
    expect(homeServiceMock.getProducts).toHaveBeenCalled();
    expect(component.bestsellers.length).toBe(1);
    expect(component.news.length).toBe(1);
    expect(component.recommended.length).toBe(1);
    expect(component.promotions.length).toBe(1);
  });

  it('should handle error on getProducts', () => {
    homeServiceMock.getProducts.mockReturnValue(throwError(() => new Error('Error')));
    component.loadProducts();
    expect(component.bestsellers.length).toBe(0);
    expect(component.news.length).toBe(0);
    expect(component.recommended.length).toBe(0);
    expect(component.promotions.length).toBe(0);
  });

  it('should default missing product arrays to empty', () => {
    homeServiceMock.getProducts.mockReturnValue(of({}));

    component.loadProducts();

    expect(component.bestsellers).toEqual([]);
    expect(component.news).toEqual([]);
    expect(component.recommended).toEqual([]);
    expect(component.promotions).toEqual([]);
  });

  it('should switch active tab with selectTab', () => {
    component.selectTab('news');
    expect(component.activeTab).toBe('news');

    component.selectTab('promotions');
    expect(component.activeTab).toBe('promotions');
  });

  it('should handle keyboard navigation between tabs', async () => {
    const root = fixture.nativeElement as HTMLElement;
    const dispatchKeydown = (key: string, index: number, shiftKey = false) => {
      const event = new KeyboardEvent('keydown', { key, shiftKey, cancelable: true });
      component.onTabKeydown(event, index);
      return event;
    };

    let event = dispatchKeydown('ArrowRight', 0);
    expect(event.defaultPrevented).toBe(true);
    expect(component.activeTab).toBe('news');
    await vi.advanceTimersByTimeAsync(1);
    expect(document.activeElement).toBe(root.querySelector('#tab-news'));

    event = dispatchKeydown('ArrowRight', 2);
    expect(event.defaultPrevented).toBe(true);
    expect(component.activeTab).toBe('bestsellers');
    await vi.advanceTimersByTimeAsync(1);
    expect(document.activeElement).toBe(root.querySelector('#tab-bestsellers'));

    event = dispatchKeydown('ArrowLeft', 0);
    expect(event.defaultPrevented).toBe(true);
    expect(component.activeTab).toBe('promotions');
    await vi.advanceTimersByTimeAsync(1);
    expect(document.activeElement).toBe(root.querySelector('#tab-promotions'));

    event = dispatchKeydown('Home', 2);
    expect(event.defaultPrevented).toBe(true);
    expect(component.activeTab).toBe('bestsellers');
    await vi.advanceTimersByTimeAsync(1);
    expect(document.activeElement).toBe(root.querySelector('#tab-bestsellers'));

    event = dispatchKeydown('End', 0);
    expect(event.defaultPrevented).toBe(true);
    expect(component.activeTab).toBe('promotions');
    await vi.advanceTimersByTimeAsync(1);
    expect(document.activeElement).toBe(root.querySelector('#tab-promotions'));

    const ignored = dispatchKeydown('Enter', 0);
    expect(ignored.defaultPrevented).toBe(false);
    expect(component.activeTab).toBe('promotions');
  });

  it('should switch tabs on click and show empty state when there are no products', () => {
    homeServiceMock.getProducts.mockReturnValue(of({}));
    component.loadProducts();
    fixture.detectChanges();

    const tabs: NodeListOf<HTMLButtonElement> =
      fixture.nativeElement.querySelectorAll('.tab-label');
    tabs[1].click();
    fixture.detectChanges();

    expect(component.activeTab).toBe('news');
    expect(tabs[1].getAttribute('aria-selected')).toBe('true');
    expect(fixture.nativeElement.querySelector('#panel-news .empty-state')?.textContent)
      .toContain('Brak produktów');
  });
});
