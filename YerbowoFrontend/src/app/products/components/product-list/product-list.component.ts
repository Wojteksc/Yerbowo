import { Component, OnInit, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { ProductCard } from 'src/app/products/models/productCard';
import { ProductService } from 'src/app/products/services/product.service';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Pagination, PaginatedResult } from 'src/app/shared/models/pagination';
import { AlertifyService } from 'src/app/core/services/alertify.service';

import { ProductCardComponent } from '../../../shared/components/product-card/product-card.component';
import { PaginationComponent } from '../../../shared/components/pagination/pagination.component';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-product-list',
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [
    RouterLink,
    ProductCardComponent,
    PaginationComponent
  ],
})
export class ProductListComponent implements OnInit {
  products: ProductCard[] = [];
  subcategory = '';
  category = '';
  search = '';
  pagination: Pagination = { currentPage: 1, itemsPerPage: 10, totalItems: 0, totalPages: 0 };

  private readonly categoryLabels: Record<string, string> = {
    'yerba-mate': 'Yerba Mate',
    zestawy: 'Zestawy',
    akcesoria: 'Akcesoria',
    herbaty: 'Herbaty',
    ziola: 'Zioła',
  };

  private readonly subcategoryLabels: Record<string, string> = {
    klasyczne: 'Klasyczne',
    'z-ziolami': 'Z ziołami',
    lagodne: 'Łagodne',
    mocne: 'Mocne',
    owocowe: 'Owocowe',
    green: 'Green',
    wyselekcjonowane: 'Wyselekcjonowane',
    ekologiczne: 'Ekologiczne',
    probki: 'Próbki',
    prezenty: 'Prezenty',
    startowe: 'Startowe',
    'dla-yerbaholikow': 'Dla yerbaholików',
    bombille: 'Bombille',
    naczynia: 'Naczynia',
    'naczynia-zdobione': 'Naczynia zdobione',
    inne: 'Inne',
    zielone: 'Zielone',
    czarne: 'Czarne',
    czerwone: 'Czerwone',
    biale: 'Białe',
    lecznicze: 'Lecznicze',
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private productService: ProductService,
    private alertify: AlertifyService
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.category = params['category'] || '';
      this.subcategory = params['subcategory'] || '';
    });

    this.route.data.subscribe(data => {
      this.search = this.category ? '' : this.route.snapshot.queryParamMap.get('search')?.trim() || '';
      const paginatedResult: PaginatedResult<ProductCard[]> = data['products'];
      this.products = paginatedResult?.result || [];
      this.pagination = paginatedResult?.pagination || this.pagination;
    });
  }

  get hasProducts(): boolean {
    return this.products.length > 0;
  }

  get categoryLabel(): string {
    if (!this.category) {
      return '';
    }

    return this.categoryLabels[this.category] || this.humanizeSlug(this.category);
  }

  get subcategoryLabel(): string {
    if (!this.subcategory) {
      return '';
    }

    return this.subcategoryLabels[this.subcategory] || this.humanizeSlug(this.subcategory);
  }

  get pageTitle(): string {
    if (this.search) {
      return `Wyniki wyszukiwania dla „${this.search}”`;
    }
    return (this.subcategoryLabel || this.categoryLabel).toUpperCase();
  }

  private humanizeSlug(slug: string): string {
    const label = slug.replace(/-/g, ' ');
    return label.charAt(0).toUpperCase() + label.slice(1);
  }

  pageChanged(event: any): void {
    if (this.search) {
      this.router.navigate(['/sklep/szukaj'], { queryParams: { search: this.search, page: event.page } });
      return;
    }
    this.pagination.currentPage = event.page;
    this.loadProducts();
  }

  loadProducts(): void {
    this.productService
      .getProducts(this.pagination.currentPage, this.pagination.itemsPerPage, this.category, this.subcategory)
      .subscribe({
        next: (response: PaginatedResult<ProductCard[]>) => {
          this.products = response.result;
          this.pagination = response.pagination;
        },
        error: error => this.alertify.error(error)
      });
  }
}
