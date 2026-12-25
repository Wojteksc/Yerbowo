import { Injectable } from '@angular/core';

import { AddressEditComponent } from '../components/address-edit/address-edit.component';

@Injectable()
export class PreventUnsavedChangesAddressEditGuard {
  canDeactivate(component: AddressEditComponent) {
    if (component.addressEditForm.dirty) {
      return confirm('Opuścić strone? Wprowadzone zmiany mogą nie zostać zapisane.');
    }
    return true;
  }
}
