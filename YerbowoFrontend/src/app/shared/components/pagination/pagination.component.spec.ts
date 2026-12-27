import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { PageChangedEvent, PaginationComponent } from './pagination.component';

@Component({
  imports: [PaginationComponent],
  template: `
    <app-pagination
      [totalItems]="35"
      [itemsPerPage]="10"
      [(currentPage)]="currentPage"
      (pageChanged)="onPageChanged($event)"
    ></app-pagination>
  `
})
class PaginationHostComponent {
  currentPage = 1;
  onPageChanged = vi.fn<(event: PageChangedEvent) => void>();
}

describe('PaginationComponent', () => {
  let component: PaginationComponent;
  let fixture: ComponentFixture<PaginationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PaginationComponent, PaginationHostComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(PaginationComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('totalItems', 35);
    fixture.componentRef.setInput('itemsPerPage', 10);
    fixture.componentRef.setInput('currentPage', 1);
    fixture.componentRef.setInput('boundaryLinks', true);
    fixture.detectChanges();
  });

  it('should compute total pages and page list', () => {
    expect(component.totalPages).toBe(4);
    expect(component.pages).toEqual([1, 2, 3, 4]);
  });

  it('should return 0 total pages and empty page list when itemsPerPage is non-positive', () => {
    component.itemsPerPage = 0;
    expect(component.totalPages).toBe(0);
    expect(component.pages).toEqual([]);
  });

  it('should emit pageChanged and update currentPage when selecting a valid different page', () => {
    const event = { preventDefault: vi.fn() } as unknown as Event;
    vi.spyOn(component.pageChanged, 'emit');

    component.selectPage(3, event);

    expect(event.preventDefault).toHaveBeenCalled();
    expect(component.currentPage()).toBe(3);
    expect(component.pageChanged.emit).toHaveBeenCalledWith({ page: 3, itemsPerPage: 10 });
  });

  it('should ignore out-of-range or same-page selections', () => {
    vi.spyOn(component.pageChanged, 'emit');

    component.selectPage(0);
    component.selectPage(5);
    component.selectPage(1);

    expect(component.pageChanged.emit).not.toHaveBeenCalled();
  });

  it('should update two-way currentPage binding and notify the parent', () => {
    const hostFixture = TestBed.createComponent(PaginationHostComponent);
    hostFixture.detectChanges();
    const pagination = hostFixture.debugElement
      .query(By.directive(PaginationComponent))
      .componentInstance as PaginationComponent;

    pagination.selectPage(2);
    hostFixture.detectChanges();

    expect(hostFixture.componentInstance.currentPage).toBe(2);
    expect(hostFixture.componentInstance.onPageChanged).toHaveBeenCalledWith({ page: 2, itemsPerPage: 10 });
  });

  it('should limit visible pages to maxSize around the current page', () => {
    component.totalItems = 100;
    component.maxSize = 5;

    component.currentPage.set(1);
    expect(component.pages).toEqual([1, 2, 3, 4, 5]);

    component.currentPage.set(5);
    expect(component.pages).toEqual([3, 4, 5, 6, 7]);

    component.currentPage.set(10);
    expect(component.pages).toEqual([6, 7, 8, 9, 10]);
  });

  it('should show all pages when maxSize is not positive or exceeds total pages', () => {
    component.totalItems = 100;

    component.maxSize = 0;
    expect(component.pages).toEqual([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]);

    component.maxSize = 20;
    expect(component.pages).toEqual([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]);
  });
});
