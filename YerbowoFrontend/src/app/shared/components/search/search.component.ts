import { Component, OnInit, OnDestroy, ViewEncapsulation, ChangeDetectionStrategy, signal } from '@angular/core';
import { ProductCard } from 'src/app/products/models/productCard';
import { ProductService } from 'src/app/products/services/product.service';
import { DataService } from 'src/app/core/services/data.service';
import { MenuStateService } from 'src/app/shared/services/menu-state.service';
import { catchError, distinctUntilChanged, EMPTY, Subject, Subscription, switchMap, timer } from 'rxjs';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-search',
  templateUrl: './search.component.html',
  styleUrls: ['./search.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [
    RouterLink,
    FormsModule,
  ],
})
export class SearchComponent implements OnInit, OnDestroy {
  totalCartProducts: any;
  menuOpen = false;
  search = '';
  readonly suggestions = signal<ProductCard[] | null>(null);
  readonly suggestionsFailed = signal(false);
  activeIndex = -1;
  private readonly terms = new Subject<string>();
  private readonly limit = 10;
  private subscription = new Subscription();

  constructor(
    private router: Router,
    private route: ActivatedRoute,
    private productService: ProductService,
    private dataService: DataService,
    private menuState: MenuStateService
  ) { }

  ngOnInit(): void {
    this.subscription.add(
      this.terms.pipe(
        distinctUntilChanged(),
        switchMap(term => {
          this.activeIndex = -1;
          this.suggestions.set(null);
          this.suggestionsFailed.set(false);
          if (term.length < 3) return EMPTY;

          return timer(250).pipe(
            switchMap(() => this.productService.getProducts(1, this.limit, undefined, undefined, term)),
            catchError(() => {
              this.suggestionsFailed.set(true);
              return EMPTY;
            })
          );
        })
      ).subscribe(page => this.suggestions.set(page.result.slice(0, this.limit)))
    );
    this.subscription.add(
      this.route.queryParamMap.subscribe(params => {
        this.closeSuggestions();
        this.search = params.get('search')?.trim() || '';
      })
    );
    this.subscription.add(
      this.dataService.cartTotal$.subscribe(total => {
        this.totalCartProducts = total;
      })
    );
    this.subscription.add(
      this.menuState.isOpen$.subscribe(open => {
        this.menuOpen = open;
      })
    );
  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  toggleMenu(): void {
    this.menuState.toggle();
  }

  updateSuggestions(value: string): void {
    this.terms.next(value.trim());
  }

  closeSuggestions(): void {
    this.updateSuggestions('');
  }

  moveSelection(event: Event, step: number, container: HTMLElement): void {
    const count = this.suggestions()?.length;
    if (!count) return;

    event.preventDefault();
    this.activeIndex = this.activeIndex < 0 && step < 0 ? count - 1 : (this.activeIndex + step + count) % count;
    container.querySelectorAll<HTMLElement>('[role="option"]')[this.activeIndex].scrollIntoView({ block: 'nearest' });
  }

  openProduct(product: ProductCard): void {
    this.closeSuggestions();
    this.router.navigate(['/sklep', product.categorySlug, product.subcategorySlug, product.slug]);
  }

  onSearch(): void {
    const selected = this.suggestions()?.[this.activeIndex];
    if (selected) {
      this.openProduct(selected);
      return;
    }
    this.closeSuggestions();
    this.search = this.search.trim();
    if (this.search) {
      this.router.navigate(['/sklep/szukaj'], { queryParams: { search: this.search } });
    }
  }
}
