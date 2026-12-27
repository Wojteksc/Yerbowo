import { Routes } from '@angular/router';
import { accountRoutes } from './account.routes';
import { preventUnsavedChangesAccountEditGuard } from './guards/prevent.unsaved.changes.account.edit.guard';
import { preventUnsavedChangesAddressEditGuard } from './guards/prevent.unsaved.changes.address.edit.guard';
import { accountEditResolver } from './resolvers/account-edit.resolver';
import { addressEditResolver } from './resolvers/address-edit.resolver';

describe('account routes', () => {
  const getRoute = (path: string): Routes[number] => {
    const route = accountRoutes[0].children?.find(r => r.path === path);
    expect(route, `route '${path}'`).toBeDefined();
    return route as Routes[number];
  };

  it('should protect account edit with the account guard and resolver', () => {
    const route = getRoute('dane');

    expect(route.canDeactivate).toEqual([preventUnsavedChangesAccountEditGuard]);
    expect(route.resolve).toEqual({ user: accountEditResolver });
  });

  it('should protect address edit with the address guard and resolver', () => {
    const route = getRoute('adresy/:id/edycja');

    expect(route.canDeactivate).toEqual([preventUnsavedChangesAddressEditGuard]);
    expect(route.canDeactivate).not.toContain(preventUnsavedChangesAccountEditGuard);
    expect(route.resolve).toEqual({ address: addressEditResolver });
  });

  it('should resolve the current user for the observed route', () => {
    const route = getRoute('obserwowane');

    expect(route.resolve).toEqual({ user: accountEditResolver });
  });

  it('should not register class-based providers for functional guards and resolvers', () => {
    expect(accountRoutes[0].providers).toBeUndefined();
  });
});
