import { AddressEditComponent } from '../components/address-edit/address-edit.component';
import { PreventUnsavedChangesAddressEditGuard } from './prevent.unsaved.changes.address.edit.guard';

describe('PreventUnsavedChangesAddressEditGuard', () => {
  let guard: PreventUnsavedChangesAddressEditGuard;
  let confirmSpy: jasmine.Spy;

  beforeEach(() => {
    guard = new PreventUnsavedChangesAddressEditGuard();
    confirmSpy = spyOn(window, 'confirm');
  });

  it('should allow leaving when the form is not dirty', () => {
    const component = { addressEditForm: { dirty: false } } as AddressEditComponent;

    expect(guard.canDeactivate(component)).toBeTrue();
    expect(confirmSpy).not.toHaveBeenCalled();
  });

  it('should ask for confirmation when the form is dirty', () => {
    confirmSpy.and.returnValue(true);
    const component = { addressEditForm: { dirty: true } } as AddressEditComponent;

    expect(guard.canDeactivate(component)).toBeTrue();
    expect(confirmSpy).toHaveBeenCalledWith('Opuścić strone? Wprowadzone zmiany mogą nie zostać zapisane.');
  });

  it('should block leaving when the user cancels confirmation', () => {
    confirmSpy.and.returnValue(false);
    const component = { addressEditForm: { dirty: true } } as AddressEditComponent;

    expect(guard.canDeactivate(component)).toBeFalse();
  });
});
