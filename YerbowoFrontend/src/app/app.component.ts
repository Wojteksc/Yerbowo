import { Component, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { NgxSonnerToaster } from 'ngx-sonner';
import { ConfirmDialogComponent } from './shared/components/confirm-dialog/confirm-dialog.component';
import { NavComponent } from './shared/components/nav/nav.component';
import { SearchComponent } from './shared/components/search/search.component';
import { MenuComponent } from './shared/components/menu/menu.component';
import { FooterComponent } from './shared/components/footer/footer.component';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [
    RouterOutlet,
    NavComponent,
    SearchComponent,
    MenuComponent,
    FooterComponent,
    NgxSonnerToaster,
    ConfirmDialogComponent
  ]
})
export class AppComponent {}
