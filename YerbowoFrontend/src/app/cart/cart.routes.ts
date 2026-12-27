import { Routes } from '@angular/router';
import { CartComponent } from './components/cart/cart.component';
import { cartResolver } from './resolvers/cart.resolver';

export const cartRoutes: Routes = [
  {
    path: '',
    component: CartComponent,
    resolve: { cart: cartResolver },
  },
];
