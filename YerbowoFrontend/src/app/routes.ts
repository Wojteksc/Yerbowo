import { Routes } from '@angular/router';
import { authGuard } from './auth/guards/auth.guard';
import { NotFoundComponent } from './shared/components/errors/not-found/not-found.component';

export const appRoutes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadChildren: () => import('./home/home.routes').then(m => m.homeRoutes)
  },
  {
    path: 'auth',
    loadChildren: () => import('./auth/auth.routes').then(m => m.authRoutes)
  },
  {
    path: 'sklep',
    loadChildren: () => import('./products/products.routes').then(m => m.productsRoutes)
  },
  {
    path: 'koszyk',
    loadChildren: () => import('./cart/cart.routes').then(m => m.cartRoutes)
  },
  {
    path: 'newsletter',
    loadChildren: () => import('./newsletter/newsletter.routes').then(m => m.newsletterRoutes)
  },
  {
    path: 'moje-konto',
    canActivate: [authGuard],
    loadChildren: () => import('./account/account.routes').then(m => m.accountRoutes),
  },
  { path: '**', component: NotFoundComponent },
];
