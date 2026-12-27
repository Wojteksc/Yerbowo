import { Component, OnInit, OnDestroy, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { DataService } from 'src/app/core/services/data.service';
import { MenuStateService } from 'src/app/shared/services/menu-state.service';
import { Subscription } from 'rxjs';
import { RouterLink } from '@angular/router';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-search',
  templateUrl: './search.component.html',
  styleUrls: ['./search.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [
    RouterLink,
    ReactiveFormsModule,
    FormsModule,
  ],
})
export class SearchComponent implements OnInit, OnDestroy {
  totalCartProducts: any;
  menuOpen = false;
  private subscription = new Subscription();

  constructor(
    private dataService: DataService,
    private menuState: MenuStateService
  ) { }

  ngOnInit(): void {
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

  onSearch(event: Event): void {
    event.preventDefault();
  }
}
