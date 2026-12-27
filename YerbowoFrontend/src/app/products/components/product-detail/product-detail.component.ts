import { Component, EventEmitter, OnInit, Output, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { ProductDetail } from 'src/app/products/models/productDetail';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { UntypedFormControl, UntypedFormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CartService } from 'src/app/cart/services/cart.service';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { DataService } from 'src/app/core/services/data.service';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-product-detail',
  templateUrl: './product-detail.component.html',
  styleUrls: ['./product-detail.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [ReactiveFormsModule, RouterLink],
})
export class ProductDetailComponent implements OnInit {
  product: ProductDetail;
  productForm: UntypedFormGroup;
  @Output() onCountCart = new EventEmitter<any>();
  totalCartProducts: any;
  categorySlug = '';
  subcategorySlug = '';

  constructor(
    private activatedRoute: ActivatedRoute,
    private cartService: CartService,
    private alertify: AlertifyService,
    private dataService: DataService
  ) { }

  ngOnInit(): void {
    this.activatedRoute.data.subscribe(data => {
      this.product = data['product'];
      this.initForm();
    });

    this.activatedRoute.params?.subscribe(params => {
      this.categorySlug = params['category'] || '';
      this.subcategorySlug = params['subcategory'] || '';
    });

    window.scrollTo(0, 0);

    this.dataService.cartTotal$.subscribe(total => {
      this.totalCartProducts = total;
      this.onCountCart.emit(total);
    });
  }

  get categoryLink(): string[] {
    return this.categorySlug ? ['/sklep', this.categorySlug] : ['/'];
  }

  get subcategoryLink(): string[] {
    if (!this.categorySlug || !this.subcategorySlug) {
      return this.categoryLink;
    }

    return ['/sklep', this.categorySlug, this.subcategorySlug];
  }

  private initForm(): void {
    this.productForm = new UntypedFormGroup({
      id: new UntypedFormControl(this.product.id, Validators.required),
      quantity: new UntypedFormControl(1, [
        Validators.required,
        Validators.min(1),
        Validators.max(this.product.stock)
      ])
    });
  }

  onSubmit(): void {
    if (this.productForm.valid) {
      const { id, quantity } = this.productForm.value;
      this.cartService.add(id, quantity).subscribe({
        next: (response) => {
          this.alertify.success('Dodano do koszyka');
          this.dataService.changeTotalCartProducts(response.totalItems);
        },
        error: (error) => {
          this.alertify.error(error);
        }
      });
    }
  }
}
