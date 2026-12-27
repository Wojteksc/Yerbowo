import { CanDeactivateFn } from '@angular/router';

import { AccountEditComponent } from '../components/account-edit/account-edit.component';

export const preventUnsavedChangesAccountEditGuard: CanDeactivateFn<AccountEditComponent> = (
  component
) => {
  if (component.accountForm.dirty) {
    return confirm('Opuścić stronę? Wprowadzone zmiany mogą nie zostać zapisane.');
  }
  return true;
};
