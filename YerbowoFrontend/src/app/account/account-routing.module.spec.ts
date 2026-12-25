import { Routes } from '@angular/router';
import { routes } from './account-routing.module';
import { PreventUnsavedChangesAccountEditGuard } from './guards/prevent.unsaved.changes.account.edit.guard';
import { PreventUnsavedChangesAddressEditGuard } from './guards/prevent.unsaved.changes.address.edit.guard';
import { AccountEditResolver } from './resolvers/account-edit.resolver';
import { AddressEditResolver } from './resolvers/address-edit.resolver';

describe('AccountRoutingModule routes', () => {
  const getRoute = (path: string): Routes[number] => {
    const route = routes.find(r => r.path === path);
    expect(route).withContext(`route '${path}'`).toBeDefined();
    return route as Routes[number];
  };

  it('should protect account edit with the account guard and resolver', () => {
    const route = getRoute('dane');

    expect(route.canDeactivate).toEqual([PreventUnsavedChangesAccountEditGuard]);
    expect(route.resolve).toEqual({ user: AccountEditResolver });
  });

  it('should protect address edit with the address guard and resolver', () => {
    const route = getRoute('adresy/:id/edycja');

    expect(route.canDeactivate).toEqual([PreventUnsavedChangesAddressEditGuard]);
    expect(route.canDeactivate).not.toContain(PreventUnsavedChangesAccountEditGuard);
    expect(route.resolve).toEqual({ address: AddressEditResolver });
  });

  it('should resolve the current user for the observed route', () => {
    const route = getRoute('obserwowane');

    expect(route.resolve).toEqual({ user: AccountEditResolver });
  });
});
