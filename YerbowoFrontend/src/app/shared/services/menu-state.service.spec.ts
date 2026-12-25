import { TestBed } from '@angular/core/testing';

import { MenuStateService } from './menu-state.service';

describe('MenuStateService', () => {
  let service: MenuStateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(MenuStateService);
  });

  it('should start closed', () => {
    expect(service.isOpen).toBeFalse();
  });

  it('should emit state changes through isOpen$', () => {
    const states: boolean[] = [];
    const subscription = service.isOpen$.subscribe(state => states.push(state));

    service.open();
    service.open();
    service.close();
    service.close();
    service.toggle();

    subscription.unsubscribe();

    expect(states).toEqual([false, true, false, true]);
    expect(service.isOpen).toBeTrue();
  });

  it('should toggle state with toggle()', () => {
    service.open();

    service.toggle();
    expect(service.isOpen).toBeFalse();

    service.toggle();
    expect(service.isOpen).toBeTrue();
  });
});
