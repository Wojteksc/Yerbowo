import { Routes } from '@angular/router';
import { ProductDetailComponent } from './components/product-detail/product-detail.component';
import { ProductListComponent } from './components/product-list/product-list.component';
import { productListResolver } from './resolvers/product-list.resolver';
import { productDetailResolver } from './resolvers/product-detail.resolver';

export const productsRoutes: Routes = [
  {
    path: '',
    children: [
      {
        path: 'szukaj',
        component: ProductListComponent,
        runGuardsAndResolvers: 'paramsOrQueryParamsChange',
        resolve: { products: productListResolver }
      },
      { path: ':category/:subcategory/:product', component: ProductDetailComponent, resolve: { product: productDetailResolver } },
      { path: ':category/:subcategory', component: ProductListComponent, resolve: { products: productListResolver } },
      { path: ':category', component: ProductListComponent, resolve: { products: productListResolver } },
    ]
  }
];
