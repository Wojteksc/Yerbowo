import { Component, OnInit, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { AccountOption } from '../../models/accountOption';

import { AccountOptionCardComponent } from '../account-option-card/account-option-card.component';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-account-option-list',
  templateUrl: './account-option-list.component.html',
  styleUrls: ['./account-option-list.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [AccountOptionCardComponent],
})
export class AccountOptionListComponent implements OnInit {
  
  readonly options: AccountOption[] = [
    { title: 'Informacja', icon: 'fa-solid fa-circle-user', link: '/moje-konto/dane' },
    { title: 'Adresy', icon: 'fa-solid fa-address-book', link: '/moje-konto/adresy' },
    { title: 'Historia zamówień', icon: 'fa-solid fa-clock-rotate-left', link: '/moje-konto/zamowienia' },
    { title: 'Obserwowane', icon: 'fa-solid fa-star', link: '/moje-konto/obserwowane' },
  ];

  constructor() {}

  ngOnInit(): void {}
}