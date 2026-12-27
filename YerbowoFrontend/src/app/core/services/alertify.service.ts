import { Injectable, inject } from '@angular/core';
import { toast } from 'ngx-sonner';
import { ConfirmDialogService } from './confirm-dialog.service';

@Injectable({
  providedIn: 'root'
})
export class AlertifyService {
  private readonly confirmDialog = inject(ConfirmDialogService);

  confirm(message: string, title: string, okCallBack: () => void): void {
    this.confirmDialog.open(message, title, okCallBack, 'Tak', 'Nie');
  }

  success(message: string, wait: number = 5): void {
    toast.success(message, {
      duration: wait === 0 ? Infinity : wait * 1000
    });
  }

  error(message: string): void {
    toast.error(message);
  }

  warning(message: string): void {
    toast.warning(message);
  }

  message(message: string): void {
    toast.info(message);
  }
}
