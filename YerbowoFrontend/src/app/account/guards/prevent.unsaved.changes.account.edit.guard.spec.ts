import { AccountEditComponent } from '../components/account-edit/account-edit.component';
import { PreventUnsavedChangesAccountEditGuard } from './prevent.unsaved.changes.account.edit.guard';

describe('PreventUnsavedChangesAccountEditGuard', () => {
  let guard: PreventUnsavedChangesAccountEditGuard;
  let confirmSpy: jasmine.Spy;

  beforeEach(() => {
    guard = new PreventUnsavedChangesAccountEditGuard();
    confirmSpy = spyOn(window, 'confirm');
  });

  it('should allow leaving when the form is not dirty', () => {
    const component = { accountForm: { dirty: false } } as AccountEditComponent;

    expect(guard.canDeactivate(component)).toBeTrue();
    expect(confirmSpy).not.toHaveBeenCalled();
  });

  it('should ask for confirmation when the form is dirty', () => {
    confirmSpy.and.returnValue(true);
    const component = { accountForm: { dirty: true } } as AccountEditComponent;

    expect(guard.canDeactivate(component)).toBeTrue();
    expect(confirmSpy).toHaveBeenCalledWith('Opuścić strone? Wprowadzone zmiany mogą nie zostać zapisane.');
  });

  it('should block leaving when the user cancels confirmation', () => {
    confirmSpy.and.returnValue(false);
    const component = { accountForm: { dirty: true } } as AccountEditComponent;

    expect(guard.canDeactivate(component)).toBeFalse();
  });
});
