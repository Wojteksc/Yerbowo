import { Component, ElementRef, HostListener, OnDestroy, OnInit, ViewChild, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { NavigationEnd, Router, RouterLink } from '@angular/router';
import { Subscription, filter } from 'rxjs';
import { MenuStateService } from 'src/app/shared/services/menu-state.service';

export interface MenuCategoryLink {
  name: string;
  link: string[];
}

export interface MenuCategory {
  name: string;
  children?: MenuCategoryLink[];
  link: string[];
}

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-menu',
  templateUrl: './menu.component.html',
  styleUrls: ['./menu.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [
    RouterLink
  ],
})
export class MenuComponent implements OnInit, OnDestroy {
  @ViewChild('drawer') drawer?: ElementRef<HTMLElement>;
  @ViewChild('closeButton') closeButton?: ElementRef<HTMLButtonElement>;

  readonly categories: MenuCategory[] = [
    {
      name: 'YERBA MATE',
      link: ['/sklep', 'yerba-mate'],
      children: [
        { name: 'KLASYCZNE', link: ['/sklep', 'yerba-mate', 'klasyczne'] },
        { name: 'Z ZIOŁAMI', link: ['/sklep', 'yerba-mate', 'z-ziolami'] },
        { name: 'ŁAGODNE', link: ['/sklep', 'yerba-mate', 'lagodne'] },
        { name: 'MOCNE', link: ['/sklep', 'yerba-mate', 'mocne'] },
        { name: 'OWOCOWE', link: ['/sklep', 'yerba-mate', 'owocowe'] },
        { name: 'GREEN', link: ['/sklep', 'yerba-mate', 'green'] },
        { name: 'WYSELEKCJONOWANE', link: ['/sklep', 'yerba-mate', 'wyselekcjonowane'] },
        { name: 'EKOLOGICZNE', link: ['/sklep', 'yerba-mate', 'ekologiczne'] },
        { name: 'PRÓBKI', link: ['/sklep', 'yerba-mate', 'probki'] },
      ],
    },
    {
      name: 'ZESTAWY',
      link: ['/sklep', 'zestawy'],
      children: [
        { name: 'PREZENTY', link: ['/sklep', 'zestawy', 'prezenty'] },
        { name: 'STARTOWE', link: ['/sklep', 'zestawy', 'startowe'] },
        { name: 'DLA YERBAHOLIKÓW', link: ['/sklep', 'zestawy', 'dla-yerbaholikow'] },
      ],
    },
    {
      name: 'AKCESORIA',
      link: ['/sklep', 'akcesoria'],
      children: [
        { name: 'BOMBILLE', link: ['/sklep', 'akcesoria', 'bombille'] },
        { name: 'NACZYNIA', link: ['/sklep', 'akcesoria', 'naczynia'] },
        { name: 'NACZYNIA ZDOBIONE', link: ['/sklep', 'akcesoria', 'naczynia-zdobione'] },
        { name: 'INNE', link: ['/sklep', 'akcesoria', 'inne'] },
      ],
    },
    {
      name: 'HERBATY',
      link: ['/sklep', 'herbaty'],
      children: [
        { name: 'ZIELONE', link: ['/sklep', 'herbaty', 'zielone'] },
        { name: 'CZARNE', link: ['/sklep', 'herbaty', 'czarne'] },
        { name: 'CZERWONE', link: ['/sklep', 'herbaty', 'czerwone'] },
        { name: 'BIAŁE', link: ['/sklep', 'herbaty', 'biale'] },
        { name: 'OWOCOWE', link: ['/sklep', 'herbaty', 'owocowe'] },
      ],
    },
    {
      name: 'ZIOŁA',
      link: ['/sklep', 'ziola'],
    },
  ];

  openCategory: number | null = null;
  menuOpen = false;

  private readonly subscriptions = new Subscription();
  private previouslyFocused: HTMLElement | null = null;

  constructor(
    private menuState: MenuStateService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.subscriptions.add(
      this.menuState.isOpen$.subscribe(open => this.handleMenuState(open))
    );

    this.subscriptions.add(
      this.router.events
        .pipe(filter(event => event instanceof NavigationEnd))
        .subscribe(() => this.closeMenu())
    );
  }

  ngOnDestroy(): void {
    document.body.classList.remove('menu-open');
    this.subscriptions.unsubscribe();
  }

  toggleCategory(index: number): void {
    this.openCategory = this.openCategory === index ? null : index;
  }

  clickedMenuItem(event: MouseEvent): void {
    if (this.isClickedLink(event.target)) {
      this.openCategory = null;
    }
  }

  isClickedLink(eventTarget: EventTarget): boolean {
    const element = eventTarget as Element | null;
    return !!element?.classList?.contains('top-menu-items-link');
  }

  collapseMenu(): void {
    this.menuState.close();
  }

  closeMenu(): void {
    this.menuState.close();
  }

  @HostListener('document:keydown', ['$event'])
  onDocumentKeydown(event: KeyboardEvent): void {
    if (!this.menuOpen) {
      return;
    }

    if (event.key === 'Escape') {
      event.preventDefault();
      this.closeMenu();
      return;
    }

    if (event.key === 'Tab') {
      this.trapFocus(event);
    }
  }

  private handleMenuState(open: boolean): void {
    if (open === this.menuOpen) {
      return;
    }

    this.menuOpen = open;

    if (open) {
      this.previouslyFocused = document.activeElement as HTMLElement | null;
      this.openCategory = null;
      document.body.classList.add('menu-open');
      setTimeout(() => this.closeButton?.nativeElement.focus());
    } else {
      document.body.classList.remove('menu-open');
      this.openCategory = null;
      const element = this.previouslyFocused;
      this.previouslyFocused = null;
      if (element && typeof element.focus === 'function') {
        setTimeout(() => element.focus());
      }
    }
  }

  private trapFocus(event: KeyboardEvent): void {
    const drawerElement = this.drawer?.nativeElement;
    if (!drawerElement) {
      return;
    }

    const focusable = Array.from(
      drawerElement.querySelectorAll<HTMLElement>(
        'a[href], button:not([disabled]), input:not([disabled]), [tabindex]:not([tabindex="-1"])'
      )
    ).filter(element => element.offsetParent !== null);

    if (focusable.length === 0) {
      return;
    }

    const first = focusable[0];
    const last = focusable[focusable.length - 1];
    const active = document.activeElement as HTMLElement | null;

    if (event.shiftKey && active === first) {
      event.preventDefault();
      last.focus();
    } else if (!event.shiftKey && active === last) {
      event.preventDefault();
      first.focus();
    }
  }
}
