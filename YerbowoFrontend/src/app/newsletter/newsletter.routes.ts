import { Routes } from '@angular/router';
import { NewsletterEmailSubscribeComponent } from './components/newsletter-email-subscribe/newsletter-email-subscribe.component';
import { NewsletterEmailUnsubscribeComponent } from './components/newsletter-email-unsubscribe/newsletter-email-unsubscribe.component';

export const newsletterRoutes: Routes = [
  { path: 'subscribe', component: NewsletterEmailSubscribeComponent },
  { path: 'unsubscribe', component: NewsletterEmailUnsubscribeComponent },
];
