import { Component, OnDestroy, OnInit, ViewEncapsulation, ChangeDetectionStrategy } from '@angular/core';
import { FormGroup, FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { AlertifyService } from 'src/app/core/services/alertify.service';
import { NewsletterService } from 'src/app/newsletter/services/newsletter.service';
import { NgClass } from '@angular/common';
import { RouterLink } from '@angular/router';

interface FooterLink {
  label: string;
  link: string[];
}

interface FooterLinkSection {
  id: string;
  title: string;
  links: FooterLink[];
}

@Component({
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-footer',
  templateUrl: './footer.component.html',
  styleUrls: ['./footer.component.css'],
  encapsulation: ViewEncapsulation.None,
  imports: [
    ReactiveFormsModule,
    NgClass,
    RouterLink
  ],
})
export class FooterComponent implements OnInit, OnDestroy {
  newsletterForm!: FormGroup;

  readonly linkSections: FooterLinkSection[] = [
    {
      id: 'shop',
      title: 'SKLEP',
      links: [
        { label: 'Yerba Mate', link: ['/sklep', 'yerba-mate'] },
        { label: 'Zestawy', link: ['/sklep', 'zestawy'] },
        { label: 'Akcesoria', link: ['/sklep', 'akcesoria'] },
        { label: 'Herbaty', link: ['/sklep', 'herbaty'] },
        { label: 'Zioła', link: ['/sklep', 'ziola'] },
      ],
    },
    {
      id: 'account',
      title: 'TWOJE KONTO',
      links: [
        { label: 'Moje konto', link: ['/moje-konto'] },
        { label: 'Historia zamówień', link: ['/moje-konto', 'zamowienia'] },
        { label: 'Adresy dostawy', link: ['/moje-konto', 'adresy'] },
        { label: 'Logowanie', link: ['/auth', 'logowanie'] },
        { label: 'Rejestracja', link: ['/auth', 'rejestracja'] },
      ],
    },
  ];

  isMobile = false;
  private readonly openSections = new Set<string>();
  private mediaQuery?: MediaQueryList;
  private mediaQueryListener?: (event: MediaQueryListEvent) => void;

  constructor(
    private newsletterService: NewsletterService,
    private fb: FormBuilder,
    private alertify: AlertifyService
  ) {}

  ngOnInit(): void {
    this.newsletterForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
    });

    if (typeof window !== 'undefined' && typeof window.matchMedia === 'function') {
      this.mediaQuery = window.matchMedia('(max-width: 699px)');
      this.isMobile = this.mediaQuery.matches;
      this.mediaQueryListener = (event: MediaQueryListEvent) => {
        this.isMobile = event.matches;
      };
      this.mediaQuery.addEventListener('change', this.mediaQueryListener);
    }
  }

  ngOnDestroy(): void {
    if (this.mediaQuery && this.mediaQueryListener) {
      this.mediaQuery.removeEventListener('change', this.mediaQueryListener);
    }
  }

  get f() {
    return this.newsletterForm.controls;
  }

  isSectionOpen(sectionId: string): boolean {
    return !this.isMobile || this.openSections.has(sectionId);
  }

  toggleSection(sectionId: string): void {
    if (!this.isMobile) {
      return;
    }

    if (this.openSections.has(sectionId)) {
      this.openSections.delete(sectionId);
    } else {
      this.openSections.add(sectionId);
    }
  }

  invite(): void {
    if (this.newsletterForm.invalid) {
      return;
    }
    const email = this.newsletterForm.value.email;
    this.newsletterService.invite(email).subscribe({
      next: (response) => this.alertify.success(response),
      error: (err) => this.alertify.error(err),
    });
  }
}
