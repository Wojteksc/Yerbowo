import {
  ActivatedRouteSnapshot,
  CanDeactivateFn,
  RouterStateSnapshot
} from '@angular/router';
import { AccountEditComponent } from '../components/account-edit/account-edit.component';
import { preventUnsavedChangesAccountEditGuard } from './prevent.unsaved.changes.account.edit.guard';

describe('preventUnsavedChangesAccountEditGuard', () => {
  const runGuard = (component: AccountEditComponent) =>
    (preventUnsavedChangesAccountEditGuard as CanDeactivateFn<AccountEditComponent>)(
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
    const component = { accountForm: { dirty: false } } as AccountEditComponent;

    expect(runGuard(component)).toBe(true);
    expect(window.confirm).not.toHaveBeenCalled();
  });

  it('should ask for confirmation when the form is dirty', () => {
    vi.mocked(window.confirm).mockReturnValue(true);
    const component = { accountForm: { dirty: true } } as AccountEditComponent;

    expect(runGuard(component)).toBe(true);
    expect(window.confirm).toHaveBeenCalledWith('Opuścić stronę? Wprowadzone zmiany mogą nie zostać zapisane.');
  });

  it('should block leaving when the user cancels confirmation', () => {
    vi.mocked(window.confirm).mockReturnValue(false);
    const component = { accountForm: { dirty: true } } as AccountEditComponent;

    expect(runGuard(component)).toBe(false);
  });
});
