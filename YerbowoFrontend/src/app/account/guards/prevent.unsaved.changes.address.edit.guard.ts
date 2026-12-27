import { CanDeactivateFn } from '@angular/router';

import { AddressEditComponent } from '../components/address-edit/address-edit.component';

export const preventUnsavedChangesAddressEditGuard: CanDeactivateFn<AddressEditComponent> = (
  component
) => {
  if (component.addressEditForm.dirty) {
    return confirm('Opuścić stronę? Wprowadzone zmiany mogą nie zostać zapisane.');
  }
  return true;
};
