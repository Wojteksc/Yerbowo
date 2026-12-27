import { Component, OnInit, ViewEncapsulation, Input, ChangeDetectionStrategy } from '@angular/core';
import { AccountOption } from '../../models/accountOption';
import { RouterLink } from '@angular/router';
import { NgClass } from '@angular/common';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-account-option-card',
  templateUrl: './account-option-card.component.html',
  styleUrls: ['./account-option-card.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [RouterLink, NgClass]
})
export class AccountOptionCardComponent implements OnInit {
  @Input() option!: AccountOption;

  constructor() { }

  ngOnInit(): void {}
}
