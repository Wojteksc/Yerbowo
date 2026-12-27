import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { RegistrationEmailVerificationComponent } from './components/registration-email-verification/registration-email-verification.component';

export const authRoutes: Routes = [
  { path: 'logowanie', component: LoginComponent },
  { path: 'rejestracja', component: RegisterComponent },
  { path: 'potwierdz-email', component: RegistrationEmailVerificationComponent },
];
