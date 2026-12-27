import { Component, OnInit, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { OrderHistoryDetail } from 'src/app/account/models/orderHistoryDetail';

import { AccountTabsComponent } from '../account-tabs/account-tabs.component';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-order-history-detail',
  templateUrl: './order-history-detail.component.html',
  styleUrls: ['./order-history-detail.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [
    AccountTabsComponent,
    RouterLink
  ],
})
export class OrderHistoryDetailComponent implements OnInit {
  order: OrderHistoryDetail | null = null;

  constructor(private activatedRoute: ActivatedRoute) {}

  ngOnInit(): void {
    this.activatedRoute.data.subscribe(data => {
      this.order = data['orderDetail'] ?? null;
    });
  }
}