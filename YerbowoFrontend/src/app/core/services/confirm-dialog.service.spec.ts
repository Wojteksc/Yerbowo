import { ConfirmDialogService } from './confirm-dialog.service';

describe('ConfirmDialogService', () => {
  let service: ConfirmDialogService;

  beforeEach(() => {
    service = new ConfirmDialogService();
  });

  it('should open, confirm and clear dialog state', () => {
    const onConfirm = vi.fn();
    service.open('Usunąć?', 'Pytanie', onConfirm);

    expect(service.state()).toEqual({
      message: 'Usunąć?',
      title: 'Pytanie',
      okLabel: 'Tak',
      cancelLabel: 'Nie',
      onConfirm
    });

    service.confirm();
    expect(service.state()).toBeNull();
    expect(onConfirm).toHaveBeenCalled();
  });

  it('should cancel without invoking callback', () => {
    const onConfirm = vi.fn();
    service.open('Usunąć?', 'Pytanie', onConfirm, 'OK', 'Anuluj');

    service.cancel();
    expect(service.state()).toBeNull();
    expect(onConfirm).not.toHaveBeenCalled();
  });

  it('should handle confirm when dialog is already closed', () => {
    expect(() => service.confirm()).not.toThrow();
  });
});
