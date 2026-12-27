import { Injectable, signal } from '@angular/core';

export interface ConfirmDialogState {
  message: string;
  title: string;
  okLabel: string;
  cancelLabel: string;
  onConfirm: () => void;
}

@Injectable({
  providedIn: 'root'
})
export class ConfirmDialogService {
  readonly state = signal<ConfirmDialogState | null>(null);

  open(
    message: string,
    title: string,
    onConfirm: () => void,
    okLabel = 'Tak',
    cancelLabel = 'Nie'
  ): void {
    this.state.set({ message, title, okLabel, cancelLabel, onConfirm });
  }

  confirm(): void {
    const current = this.state();
    this.state.set(null);
    current?.onConfirm();
  }

  cancel(): void {
    this.state.set(null);
  }
}
