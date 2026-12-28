import { ChangeDetectorRef } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ConfirmDialogComponent } from './confirm-dialog.component';
import { ConfirmDialogService } from 'src/app/core/services/confirm-dialog.service';

it('should use the dialog service provided by its host injector', async () => {
  await TestBed.configureTestingModule({ imports: [ConfirmDialogComponent] })
    .overrideComponent(ConfirmDialogComponent, { add: { providers: [ConfirmDialogService] } })
    .compileComponents();
  const fixture = TestBed.createComponent(ConfirmDialogComponent);
  const local = fixture.debugElement.injector.get(ConfirmDialogService);
  local.open('Local message', 'Title', vi.fn());
  fixture.detectChanges();

  expect(fixture.nativeElement.textContent).toContain('Local message');
  expect(TestBed.inject(ConfirmDialogService).state()).toBeNull();
});

describe('ConfirmDialogComponent', () => {
  let component: ConfirmDialogComponent;
  let fixture: ComponentFixture<ConfirmDialogComponent>;
  let service: ConfirmDialogService;

  const getButtons = (): HTMLButtonElement[] =>
    Array.from(fixture.nativeElement.querySelectorAll('button'));

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ConfirmDialogComponent]
    }).compileComponents();

    service = TestBed.inject(ConfirmDialogService);
    fixture = TestBed.createComponent(ConfirmDialogComponent);
    component = fixture.componentInstance;
    document.body.appendChild(fixture.nativeElement);
    fixture.detectChanges();
  });

  afterEach(() => {
    fixture.nativeElement.remove();
    document.querySelectorAll('[data-test-trigger]').forEach(element => element.remove());
    document.body.focus();
  });

  it('should close on Escape when open', () => {
    service.open('Treść', 'Tytuł', () => {});
    fixture.detectChanges();

    component.onEscape();
    expect(service.state()).toBeNull();
  });

  it('should preserve the original focus target when focus escapes during an update', () => {
    const trigger = document.createElement('button');
    trigger.setAttribute('data-test-trigger', '');
    document.body.appendChild(trigger);
    trigger.focus();
    const confirm = vi.fn();
    service.open('First message', 'Title', confirm);
    fixture.detectChanges();
    getButtons()[0].blur();
    service.open('Updated message', 'Title', confirm);
    fixture.detectChanges();
    expect(document.activeElement).toBe(getButtons()[0]);
    getButtons()[1].click();
    fixture.detectChanges();
    expect(confirm).toHaveBeenCalledOnce();
    expect(document.activeElement).toBe(trigger);
  });

  it('should wait for a detached view to render before focusing the dialog', () => {
    const view = fixture.debugElement.injector.get(ChangeDetectorRef);
    view.detach();
    service.open('Message', 'Title', vi.fn());
    TestBed.tick();
    expect(getButtons()).toHaveLength(0);
    view.reattach();
    fixture.detectChanges();
    expect(document.activeElement).toBe(getButtons()[0]);
  });

  it('should do nothing on Escape when closed', () => {
    vi.spyOn(service, 'cancel');
    component.onEscape();
    expect(service.cancel).not.toHaveBeenCalled();
  });

  it('should only dismiss on cancel or a click outside the dialog', () => {
    const confirm = vi.fn();
    service.open('Message', 'Title', confirm);
    fixture.detectChanges();
    fixture.nativeElement.querySelector('.confirm-dialog').click();
    expect(service.state()).not.toBeNull();
    getButtons()[0].click();
    expect(service.state()).toBeNull();
    service.open('Message', 'Title', confirm);
    fixture.detectChanges();
    fixture.nativeElement.querySelector('.confirm-backdrop').click();
    expect(service.state()).toBeNull();
    expect(confirm).not.toHaveBeenCalled();
  });

  it('should focus the cancel button on open and restore focus on close', () => {
    const trigger = document.createElement('button');
    trigger.setAttribute('data-test-trigger', '');
    document.body.appendChild(trigger);
    trigger.focus();

    service.open('Treść', 'Tytuł', () => {});
    fixture.detectChanges();

    const [cancelButton] = getButtons();
    expect(document.activeElement).toBe(cancelButton);

    service.cancel();
    fixture.detectChanges();

    expect(document.activeElement).toBe(trigger);
  });

  it('should trap Tab focus inside the dialog', () => {
    service.open('Treść', 'Tytuł', () => {});
    fixture.detectChanges();

    const [cancelButton, okButton] = getButtons();
    okButton.focus();

    const tabEvent = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });
    component.onDocumentKeydown(tabEvent);
    expect(tabEvent.defaultPrevented).toBe(true);
    expect(document.activeElement).toBe(cancelButton);

    cancelButton.focus();
    const shiftTabEvent = new KeyboardEvent('keydown', { key: 'Tab', shiftKey: true, cancelable: true });
    component.onDocumentKeydown(shiftTabEvent);
    expect(shiftTabEvent.defaultPrevented).toBe(true);
    expect(document.activeElement).toBe(okButton);

    cancelButton.focus();
    const middleTabEvent = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });
    component.onDocumentKeydown(middleTabEvent);
    expect(middleTabEvent.defaultPrevented).toBe(false);
    expect(document.activeElement).toBe(cancelButton);
  });

  it('should keep focus inside the dialog when its state is updated', () => {
    service.open('First message', 'Title', () => {});
    fixture.detectChanges();

    const [, okButton] = getButtons();
    okButton.focus();
    service.open('Updated message', 'Title', () => {});
    fixture.detectChanges();

    expect(document.activeElement).toBe(okButton);
  });

  it('should move focus into the dialog when Tab is pressed outside it', () => {
    const outsideButton = document.createElement('button');
    outsideButton.setAttribute('data-test-trigger', '');
    document.body.appendChild(outsideButton);
    outsideButton.focus();

    service.open('Treść', 'Tytuł', () => {});
    fixture.detectChanges();
    outsideButton.focus();

    const tabEvent = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });
    component.onDocumentKeydown(tabEvent);

    expect(tabEvent.defaultPrevented).toBe(true);
    expect(document.activeElement).toBe(getButtons()[0]);
  });

  it('should ignore non-Tab keys and Tab presses while closed', () => {
    const enterEvent = new KeyboardEvent('keydown', { key: 'Enter', cancelable: true });
    component.onDocumentKeydown(enterEvent);
    expect(enterEvent.defaultPrevented).toBe(false);

    const tabEvent = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });
    component.onDocumentKeydown(tabEvent);
    expect(tabEvent.defaultPrevented).toBe(false);
  });

  it('should close on Escape keydown event dispatched on document', () => {
    service.open('Message', 'Title', () => {});
    fixture.detectChanges();

    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));

    expect(service.state()).toBeNull();
  });

  it('should trap focus on Tab keydown event dispatched on document', () => {
    service.open('Message', 'Title', () => {});
    fixture.detectChanges();

    const [cancelButton, okButton] = getButtons();
    okButton.focus();
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Tab', cancelable: true }));

    expect(document.activeElement).toBe(cancelButton);
  });

  it('should focus the dialog container when there are no focusable elements', () => {
    service.open('Message', 'Title', () => {});
    fixture.detectChanges();

    const dialog = fixture.nativeElement.querySelector('.confirm-dialog') as HTMLElement;
    getButtons().forEach(button => button.remove());
    const tabEvent = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });

    component.onDocumentKeydown(tabEvent);

    expect(tabEvent.defaultPrevented).toBe(true);
    expect(document.activeElement).toBe(dialog);
  });

  it('should cycle focus from the dialog container with Tab and Shift+Tab', () => {
    service.open('Message', 'Title', () => {});
    fixture.detectChanges();

    const dialog = fixture.nativeElement.querySelector('.confirm-dialog') as HTMLElement;
    const [cancelButton, okButton] = getButtons();

    dialog.focus();
    const shiftTabEvent = new KeyboardEvent('keydown', { key: 'Tab', shiftKey: true, cancelable: true });
    component.onDocumentKeydown(shiftTabEvent);
    expect(shiftTabEvent.defaultPrevented).toBe(true);
    expect(document.activeElement).toBe(okButton);

    dialog.focus();
    const tabEvent = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });
    component.onDocumentKeydown(tabEvent);
    expect(tabEvent.defaultPrevented).toBe(true);
    expect(document.activeElement).toBe(cancelButton);
  });

  it('should ignore Tab when the dialog element has not rendered yet', () => {
    service.open('Message', 'Title', () => {});
    const tabEvent = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });

    component.onDocumentKeydown(tabEvent);

    expect(tabEvent.defaultPrevented).toBe(false);
    service.cancel();
  });
});
