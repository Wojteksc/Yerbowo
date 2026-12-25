import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class MenuStateService {
  private readonly openSubject = new BehaviorSubject<boolean>(false);

  readonly isOpen$: Observable<boolean> = this.openSubject.asObservable();

  get isOpen(): boolean {
    return this.openSubject.value;
  }

  open(): void {
    if (!this.openSubject.value) {
      this.openSubject.next(true);
    }
  }

  close(): void {
    if (this.openSubject.value) {
      this.openSubject.next(false);
    }
  }

  toggle(): void {
    this.openSubject.next(!this.openSubject.value);
  }
}
