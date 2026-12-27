import { TestBed } from '@angular/core/testing';
import { toast } from 'ngx-sonner';
import type { Mocked } from 'vitest';
import { AlertifyService } from './alertify.service';
import { ConfirmDialogService } from './confirm-dialog.service';

describe('AlertifyService', () => {
  let service: AlertifyService;
  let confirmDialog: Mocked<Pick<ConfirmDialogService, 'open'>>;

  beforeEach(() => {
    confirmDialog = { open: vi.fn() };

    TestBed.configureTestingModule({
      providers: [
        AlertifyService,
        { provide: ConfirmDialogService, useValue: confirmDialog }
      ]
    });

    service = TestBed.inject(AlertifyService);
  });

  it('should delegate confirm to ConfirmDialogService with Polish labels', () => {
    const okCallback = vi.fn();

    service.confirm('Potwierdź akcję', 'Uwaga', okCallback);

    expect(confirmDialog.open).toHaveBeenCalledWith(
      'Potwierdź akcję',
      'Uwaga',
      okCallback,
      'Tak',
      'Nie'
    );
  });

  it('should call toast.success with default duration', () => {
    vi.spyOn(toast, 'success').mockImplementation(() => '');
    service.success('Sukces!');
    expect(toast.success).toHaveBeenCalledWith('Sukces!', { duration: 5000 });
  });

  it('should call toast.success with custom wait time', () => {
    vi.spyOn(toast, 'success').mockImplementation(() => '');
    service.success('Szybki sukces!', 10);
    expect(toast.success).toHaveBeenCalledWith('Szybki sukces!', { duration: 10000 });
  });

  it('should keep toast open when wait time is zero', () => {
    vi.spyOn(toast, 'success').mockImplementation(() => '');
    service.success('Stały sukces!', 0);
    expect(toast.success).toHaveBeenCalledWith('Stały sukces!', { duration: Infinity });
  });

  it('should call toast.error with message', () => {
    vi.spyOn(toast, 'error').mockImplementation(() => '');
    service.error('Błąd!');
    expect(toast.error).toHaveBeenCalledWith('Błąd!');
  });

  it('should call toast.warning with message', () => {
    vi.spyOn(toast, 'warning').mockImplementation(() => '');
    service.warning('Ostrzeżenie!');
    expect(toast.warning).toHaveBeenCalledWith('Ostrzeżenie!');
  });

  it('should call toast.info with message', () => {
    vi.spyOn(toast, 'info').mockImplementation(() => '');
    service.message('Informacja!');
    expect(toast.info).toHaveBeenCalledWith('Informacja!');
  });
});
