import { Component, EventEmitter, Input, Output, model } from '@angular/core';

export interface PageChangedEvent {
  page: number;
  itemsPerPage: number;
}

@Component({
  selector: 'app-pagination',
  templateUrl: './pagination.component.html',
  styleUrls: ['./pagination.component.css'],
})
export class PaginationComponent {
  @Input() totalItems = 0;
  @Input() itemsPerPage = 10;
  readonly currentPage = model(1);
  @Input() boundaryLinks = false;
  @Input() maxSize = 0;
  @Input() previousText = '‹';
  @Input() nextText = '›';
  @Input() firstText = '«';
  @Input() lastText = '»';

  @Output() pageChanged = new EventEmitter<PageChangedEvent>();

  get totalPages(): number {
    if (this.itemsPerPage <= 0) {
      return 0;
    }
    return Math.ceil(this.totalItems / this.itemsPerPage);
  }

  get pages(): number[] {
    const total = this.totalPages;
    if (total <= 0) {
      return [];
    }
    if (this.maxSize <= 0 || total <= this.maxSize) {
      return Array.from({ length: total }, (_, i) => i + 1);
    }

    const current = Math.min(Math.max(this.currentPage(), 1), total);
    let start = current - Math.floor(this.maxSize / 2);
    let end = start + this.maxSize - 1;

    if (start < 1) {
      start = 1;
      end = Math.min(total, this.maxSize);
    }
    if (end > total) {
      end = total;
      start = Math.max(1, total - this.maxSize + 1);
    }

    return Array.from({ length: end - start + 1 }, (_, i) => start + i);
  }

  selectPage(page: number, event?: Event): void {
    event?.preventDefault();
    if (page < 1 || page > this.totalPages || page === this.currentPage()) {
      return;
    }
    this.currentPage.set(page);
    this.pageChanged.emit({ page, itemsPerPage: this.itemsPerPage });
  }
}
