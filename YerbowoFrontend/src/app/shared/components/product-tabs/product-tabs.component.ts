import { Component, OnInit, ViewEncapsulation } from '@angular/core';
import { HomeProducts } from 'src/app/shared/models/homeProducts';
import { ProductCard } from 'src/app/products/models/productCard';
import { HomeService } from 'src/app/home/services/home.service';

type ProductTab = 'bestsellers' | 'news' | 'promotions';

@Component({
  selector: 'app-product-tabs',
  templateUrl: './product-tabs.component.html',
  styleUrls: ['./product-tabs.component.css'],
  encapsulation: ViewEncapsulation.None,
})
export class ProductTabsComponent implements OnInit {
  bestsellers: ProductCard[] = [];
  news: ProductCard[] = [];
  recommended: ProductCard[] = [];
  promotions: ProductCard[] = [];
  activeTab: ProductTab = 'bestsellers';
  isLoading = true;

  private readonly tabOrder: ProductTab[] = ['bestsellers', 'news', 'promotions'];

  constructor(private homeService: HomeService) { }

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
    this.isLoading = true;
    this.homeService.getProducts().subscribe({
      next: (homeProducts: HomeProducts) => {
        this.bestsellers = homeProducts.bestsellers || [];
        this.news = homeProducts.news || [];
        this.recommended = homeProducts.recommended || [];
        this.promotions = homeProducts.promotions || [];
        this.isLoading = false;
      },
      error: () => {
        this.bestsellers = [];
        this.news = [];
        this.recommended = [];
        this.promotions = [];
        this.isLoading = false;
      }
    });
  }

  selectTab(tab: ProductTab): void {
    this.activeTab = tab;
  }

  onTabKeydown(event: KeyboardEvent, index: number): void {
    let nextIndex: number | null = null;

    if (event.key === 'ArrowRight') {
      nextIndex = (index + 1) % this.tabOrder.length;
    } else if (event.key === 'ArrowLeft') {
      nextIndex = (index - 1 + this.tabOrder.length) % this.tabOrder.length;
    } else if (event.key === 'Home') {
      nextIndex = 0;
    } else if (event.key === 'End') {
      nextIndex = this.tabOrder.length - 1;
    }

    if (nextIndex === null) {
      return;
    }

    event.preventDefault();
    const nextTab = this.tabOrder[nextIndex];
    this.activeTab = nextTab;
    setTimeout(() => document.getElementById('tab-' + nextTab)?.focus());
  }
}
