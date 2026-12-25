import { ComponentFixture, TestBed, fakeAsync, tick } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { NavigationEnd, Router } from '@angular/router';
import { ElementRef } from '@angular/core';
import { Subject } from 'rxjs';

import { MenuComponent } from './menu.component';
import { MenuStateService } from 'src/app/shared/services/menu-state.service';

describe('MenuComponent', () => {
  let component: MenuComponent;
  let fixture: ComponentFixture<MenuComponent>;
  let menuState: MenuStateService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [MenuComponent],
      imports: [RouterTestingModule]
    }).compileComponents();

    menuState = TestBed.inject(MenuStateService);
    fixture = TestBed.createComponent(MenuComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('isClickedLink should return true for menu link element', () => {
    const link = document.createElement('a');
    link.className = 'top-menu-items-link';

    expect(component.isClickedLink(link)).toBeTrue();
  });

  it('isClickedLink should return false for other elements', () => {
    const other = document.createElement('div');
    other.className = 'top-menu-items';

    expect(component.isClickedLink(other)).toBeFalse();
  });

  it('isClickedLink should return true for a link with additional classes', () => {
    const link = document.createElement('a');
    link.className = 'top-menu-items-link top-menu-all-link';

    expect(component.isClickedLink(link)).toBeTrue();
  });

  it('clickedMenuItem should check the clicked target', () => {
    spyOn(component, 'isClickedLink').and.returnValue(true);
    const target = document.createElement('a');

    component.clickedMenuItem({ target } as unknown as MouseEvent);

    expect(component.isClickedLink).toHaveBeenCalledWith(target);
  });

  it('collapseMenu should close the mobile menu', fakeAsync(() => {
    menuState.open();
    fixture.detectChanges();

    component.collapseMenu();
    fixture.detectChanges();
    tick();

    expect(menuState.isOpen).toBeFalse();
  }));

  it('toggleCategory should open and close the selected category', () => {
    component.toggleCategory(1);
    expect(component.openCategory).toBe(1);

    component.toggleCategory(1);
    expect(component.openCategory).toBeNull();
  });

  it('should render working links for every desktop category and subcategory', () => {
    const root = fixture.nativeElement as HTMLElement;
    const links = Array.from(root.querySelectorAll<HTMLAnchorElement>('.top-menu-items a'));
    const findLink = (label: string) =>
      links.find(link => link.textContent?.trim() === label);

    expect(links.length).toBe(26);
    links.forEach(link => {
      expect(link.getAttribute('href')).toMatch(/^\/sklep\//);
      expect(link.hasAttribute('disabled')).toBeFalse();
    });
    expect(findLink('KLASYCZNE')?.getAttribute('href')).toBe('/sklep/yerba-mate/klasyczne');
    expect(findLink('WYSELEKCJONOWANE')?.getAttribute('href')).toBe(
      '/sklep/yerba-mate/wyselekcjonowane'
    );
    expect(findLink('NACZYNIA ZDOBIONE')?.getAttribute('href')).toBe(
      '/sklep/akcesoria/naczynia-zdobione'
    );
    expect(findLink('INNE')?.getAttribute('href')).toBe('/sklep/akcesoria/inne');
    expect(findLink('ZIOŁA')?.getAttribute('href')).toBe('/sklep/ziola');

    const allProductsLinks = Array.from(
      root.querySelectorAll<HTMLAnchorElement>('.top-menu-all-link')
    );
    expect(allProductsLinks.map(link => link.getAttribute('href'))).toEqual([
      '/sklep/yerba-mate',
      '/sklep/zestawy',
      '/sklep/akcesoria',
      '/sklep/herbaty',
    ]);
  });

  it('should render all-products links in the mobile drawer for categories with children', () => {
    const root = fixture.nativeElement as HTMLElement;
    const allProductsLinks = Array.from(
      root.querySelectorAll<HTMLAnchorElement>('.mobile-drawer .drawer-all-link')
    );

    expect(allProductsLinks.map(link => link.getAttribute('href'))).toEqual([
      '/sklep/yerba-mate',
      '/sklep/zestawy',
      '/sklep/akcesoria',
      '/sklep/herbaty',
    ]);
    allProductsLinks.forEach(link => {
      expect(link.textContent?.trim()).toBe('Wszystkie produkty');
    });
  });

  it('should toggle category aria-expanded and open class on click', () => {
    const root = fixture.nativeElement as HTMLElement;
    const categoryButton = root.querySelector<HTMLButtonElement>('.top-menu-category')!;
    const firstItem = root.querySelector<HTMLLIElement>('.top-menu-item')!;

    expect(categoryButton.getAttribute('aria-expanded')).toBe('false');

    categoryButton.click();
    fixture.detectChanges();

    expect(categoryButton.getAttribute('aria-expanded')).toBe('true');
    expect(firstItem.classList.contains('open')).toBeTrue();
  });

  it('should close the menu on NavigationEnd', fakeAsync(() => {
    const router = TestBed.inject(Router);
    menuState.open();
    fixture.detectChanges();
    tick();

    (router.events as Subject<unknown>).next(new NavigationEnd(1, '/sklep', '/sklep'));
    fixture.detectChanges();
    tick();

    expect(menuState.isOpen).toBeFalse();
    expect(component.menuOpen).toBeFalse();
  }));

  it('should ignore document keydown when menu is closed', () => {
    const event = new KeyboardEvent('keydown', { key: 'Escape', cancelable: true });

    component.onDocumentKeydown(event);

    expect(event.defaultPrevented).toBeFalse();
    expect(menuState.isOpen).toBeFalse();
  });

  it('should close the menu on Escape and ignore other keys while open', fakeAsync(() => {
    menuState.open();
    fixture.detectChanges();
    tick();

    const enterEvent = new KeyboardEvent('keydown', { key: 'Enter', cancelable: true });
    component.onDocumentKeydown(enterEvent);
    expect(enterEvent.defaultPrevented).toBeFalse();
    expect(menuState.isOpen).toBeTrue();

    const escapeEvent = new KeyboardEvent('keydown', { key: 'Escape', cancelable: true });
    component.onDocumentKeydown(escapeEvent);
    fixture.detectChanges();
    tick();

    expect(escapeEvent.defaultPrevented).toBeTrue();
    expect(menuState.isOpen).toBeFalse();
    expect(component.menuOpen).toBeFalse();
  }));

  it('should update body class and restore focus when toggling the drawer', fakeAsync(() => {
    const trigger = document.createElement('button');
    document.body.appendChild(trigger);
    trigger.focus();
    const closeButton = component.closeButton!.nativeElement;
    const closeButtonFocusSpy = spyOn(closeButton, 'focus').and.callThrough();

    menuState.open();
    fixture.detectChanges();
    tick();

    expect(component.menuOpen).toBeTrue();
    expect(document.body.classList.contains('menu-open')).toBeTrue();
    expect(closeButtonFocusSpy).toHaveBeenCalled();

    trigger.blur();
    component.closeMenu();
    fixture.detectChanges();
    tick();

    expect(component.menuOpen).toBeFalse();
    expect(document.body.classList.contains('menu-open')).toBeFalse();
    expect(document.activeElement).toBe(trigger);

    trigger.remove();
  }));

  it('should return early from focus trap when drawer is missing or empty', fakeAsync(() => {
    menuState.open();
    fixture.detectChanges();
    tick();

    component.drawer = undefined;
    const missingDrawerEvent = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });
    component.onDocumentKeydown(missingDrawerEvent);
    expect(missingDrawerEvent.defaultPrevented).toBeFalse();

    component.drawer = new ElementRef(document.createElement('div'));
    const emptyDrawerEvent = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });
    component.onDocumentKeydown(emptyDrawerEvent);
    expect(emptyDrawerEvent.defaultPrevented).toBeFalse();
  }));

  it('should trap focus inside the drawer', fakeAsync(() => {
    menuState.open();
    fixture.detectChanges();
    tick();

    const first = document.createElement('button');
    const hidden = document.createElement('button');
    const last = document.createElement('button');
    [first, hidden, last].forEach(button => document.body.appendChild(button));
    Object.defineProperty(first, 'offsetParent', { value: document.body, configurable: true });
    Object.defineProperty(hidden, 'offsetParent', { value: null, configurable: true });
    Object.defineProperty(last, 'offsetParent', { value: document.body, configurable: true });

    component.drawer = {
      nativeElement: { querySelectorAll: () => [first, hidden, last] }
    } as unknown as ElementRef<HTMLElement>;

    first.focus();
    const forwardFromFirst = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });
    component.onDocumentKeydown(forwardFromFirst);
    expect(forwardFromFirst.defaultPrevented).toBeFalse();
    expect(document.activeElement).toBe(first);

    last.focus();
    const forwardFromLast = new KeyboardEvent('keydown', { key: 'Tab', cancelable: true });
    component.onDocumentKeydown(forwardFromLast);
    expect(forwardFromLast.defaultPrevented).toBeTrue();
    expect(document.activeElement).toBe(first);

    const backwardFromFirst = new KeyboardEvent('keydown', {
      key: 'Tab',
      shiftKey: true,
      cancelable: true
    });
    component.onDocumentKeydown(backwardFromFirst);
    expect(backwardFromFirst.defaultPrevented).toBeTrue();
    expect(document.activeElement).toBe(last);

    const backwardFromLast = new KeyboardEvent('keydown', {
      key: 'Tab',
      shiftKey: true,
      cancelable: true
    });
    component.onDocumentKeydown(backwardFromLast);
    expect(backwardFromLast.defaultPrevented).toBeFalse();
    expect(document.activeElement).toBe(last);

    first.remove();
    hidden.remove();
    last.remove();
  }));
});
