import { DOCUMENT } from '@angular/common';
import { Component, ElementRef, HostListener, afterRenderEffect, inject, viewChild } from '@angular/core';
import { ConfirmDialogService } from 'src/app/core/services/confirm-dialog.service';

@Component({
  selector: 'app-confirm-dialog',
  templateUrl: './confirm-dialog.component.html',
  styleUrls: ['./confirm-dialog.component.css'],
})
export class ConfirmDialogComponent {
  readonly dialog = inject(ConfirmDialogService);
  private readonly document = inject(DOCUMENT);
  private readonly dialogElement = viewChild<ElementRef<HTMLElement>>('dialogElement');
  private readonly cancelButton = viewChild<ElementRef<HTMLButtonElement>>('cancelButton');
  private previouslyFocusedElement: HTMLElement | null = null;

  constructor() {
    afterRenderEffect(() => {
      const state = this.dialog.state();
      const dialogElement = this.dialogElement()?.nativeElement;

      if (state && dialogElement) {
        const activeElement = this.document.activeElement;
        if (!dialogElement.contains(activeElement)) {
          if (!this.previouslyFocusedElement && activeElement instanceof HTMLElement) {
            this.previouslyFocusedElement = activeElement;
          }
          this.cancelButton()?.nativeElement.focus();
        }
      } else if (!state) {
        this.previouslyFocusedElement?.focus();
        this.previouslyFocusedElement = null;
      }
    });
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    if (this.dialog.state()) {
      this.dialog.cancel();
    }
  }

  @HostListener('document:keydown', ['$event'])
  onDocumentKeydown(event: KeyboardEvent): void {
    if (event.key === 'Tab') {
      this.trapFocus(event);
    }
  }

  private trapFocus(event: KeyboardEvent): void {
    if (!this.dialog.state()) {
      return;
    }

    const dialogElement = this.dialogElement()?.nativeElement;
    if (!dialogElement) {
      return;
    }

    const focusableElements = Array.from(
      dialogElement.querySelectorAll<HTMLElement>(
        'button:not([disabled]), [href], input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])'
      )
    );

    if (focusableElements.length === 0) {
      event.preventDefault();
      dialogElement.focus();
      return;
    }

    const firstElement = focusableElements[0];
    const lastElement = focusableElements[focusableElements.length - 1];
    const activeElement = this.document.activeElement;
    const focusOnContainerOrOutside =
      activeElement === dialogElement || !dialogElement.contains(activeElement);

    if (event.shiftKey && (activeElement === firstElement || focusOnContainerOrOutside)) {
      event.preventDefault();
      lastElement.focus();
    } else if (!event.shiftKey && (activeElement === lastElement || focusOnContainerOrOutside)) {
      event.preventDefault();
      firstElement.focus();
    }
  }
}
