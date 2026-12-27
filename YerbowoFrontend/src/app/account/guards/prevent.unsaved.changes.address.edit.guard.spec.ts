import {
  ActivatedRouteSnapshot,
  CanDeactivateFn,
  RouterStateSnapshot
} from '@angular/router';
import { AddressEditComponent } from '../components/address-edit/address-edit.component';
import { preventUnsavedChangesAddressEditGuard } from './prevent.unsaved.changes.address.edit.guard';

describe('preventUnsavedChangesAddressEditGuard', () => {
  const runGuard = (component: AddressEditComponent) =>
    (preventUnsavedChangesAddressEditGuard as CanDeactivateFn<AddressEditComponent>)(
      component,
      {} as ActivatedRouteSnapshot,
      {} as RouterStateSnapshot,
      {} as RouterStateSnapshot
    );

  beforeEach(() => {
    vi.spyOn(window, 'confirm');
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('should allow leaving when the form is not dirty', () => {
    const component = { addressEditForm: { dirty: false } } as AddressEditComponent;

    expect(runGuard(component)).toBe(true);
    expect(window.confirm).not.toHaveBeenCalled();
  });

  it('should ask for confirmation when the form is dirty', () => {
    vi.mocked(window.confirm).mockReturnValue(true);
    const component = { addressEditForm: { dirty: true } } as AddressEditComponent;

    expect(runGuard(component)).toBe(true);
    expect(window.confirm).toHaveBeenCalledWith('Opuścić stronę? Wprowadzone zmiany mogą nie zostać zapisane.');
  });

  it('should block leaving when the user cancels confirmation', () => {
    vi.mocked(window.confirm).mockReturnValue(false);
    const component = { addressEditForm: { dirty: true } } as AddressEditComponent;

    expect(runGuard(component)).toBe(false);
  });
});
