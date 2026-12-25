import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';

import { MenuComponent } from './menu.component';

describe('MenuComponent', () => {
  let component: MenuComponent;
  let fixture: ComponentFixture<MenuComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [MenuComponent],
      imports: [RouterTestingModule]
    }).compileComponents();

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

  it('clickedMenuItem should check the clicked target', () => {
    spyOn(component, 'isClickedLink').and.returnValue(true);
    const target = document.createElement('a');

    component.clickedMenuItem({ target } as unknown as MouseEvent);

    expect(component.isClickedLink).toHaveBeenCalledWith(target);
  });

  it('collapseMenu should uncheck the menu toggle', () => {
    const toggle = document.createElement('input') as HTMLInputElement;
    toggle.checked = true;
    spyOn(document, 'getElementById').and.returnValue(toggle);

    component.collapseMenu();

    expect(document.getElementById).toHaveBeenCalledWith('top-menu-toggle');
    expect(toggle.checked).toBeFalse();
  });
});
