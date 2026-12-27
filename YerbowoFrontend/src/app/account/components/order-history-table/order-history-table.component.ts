import { Component, OnInit, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { OrderHistoryItem } from 'src/app/account/models/orderHistoryItem';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AccountTabsComponent } from '../account-tabs/account-tabs.component';


@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-order-history-table',
  templateUrl: './order-history-table.component.html',
  styleUrls: ['./order-history-table.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [
    AccountTabsComponent,
    RouterLink
  ],
})
export class OrderHistoryTableComponent implements OnInit {
  orders: OrderHistoryItem[] = [];

  constructor(private activatedRoute: ActivatedRoute) {}

  ngOnInit(): void {
    this.activatedRoute.data.subscribe(data => {
      this.orders = data['orderHistory'] ?? [];
    });
  }
}