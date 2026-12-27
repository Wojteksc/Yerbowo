import { Routes } from '@angular/router';
import { preventUnsavedChangesAccountEditGuard } from 'src/app/account/guards/prevent.unsaved.changes.account.edit.guard';
import { preventUnsavedChangesAddressEditGuard } from 'src/app/account/guards/prevent.unsaved.changes.address.edit.guard';
import { accountEditResolver } from 'src/app/account/resolvers/account-edit.resolver';
import { orderHistoryTableResolver } from 'src/app/account/resolvers/order-history-table.resolver';
import { orderHistoryDetailResolver } from 'src/app/account/resolvers/order-history-detail.resolver';
import { addressListResolver } from 'src/app/account/resolvers/address-list.resolver';
import { addressEditResolver } from 'src/app/account/resolvers/address-edit.resolver';
import { AccountOptionListComponent } from './components/account-option-list/account-option-list.component';
import { AccountEditComponent } from './components/account-edit/account-edit.component';
import { OrderHistoryTableComponent } from './components/order-history-table/order-history-table.component';
import { OrderHistoryDetailComponent } from './components/order-history-detail/order-history-detail.component';
import { AddressListComponent } from './components/address-list/address-list.component';
import { AddressEditComponent } from './components/address-edit/address-edit.component';
import { AddressAddComponent } from './components/address-add/address-add.component';

const routes: Routes = [
  {
    path: '',
    component: AccountOptionListComponent
  },
  {
    path: 'dane',
    component: AccountEditComponent,
    resolve: { user: accountEditResolver },
    canDeactivate: [preventUnsavedChangesAccountEditGuard]
  },
  {
    path: 'zamowienia',
    component: OrderHistoryTableComponent,
    resolve: { orderHistory: orderHistoryTableResolver }
  },
  {
    path: 'zamowienia/:id',
    component: OrderHistoryDetailComponent,
    resolve: { orderDetail: orderHistoryDetailResolver }
  },
  {
    path: 'adresy',
    component: AddressListComponent,
    resolve: { addresses: addressListResolver }
  },
  {
    path: 'adresy/:id/edycja',
    component: AddressEditComponent,
    resolve: { address: addressEditResolver },
    canDeactivate: [preventUnsavedChangesAddressEditGuard]
  },
  {
    path: 'adresy/dodaj',
    component: AddressAddComponent
  },
  {
    path: 'obserwowane',
    component: AccountEditComponent,
    resolve: { user: accountEditResolver }
  },
];

export const accountRoutes: Routes = [
  {
    path: '',
    children: routes
  }
];
