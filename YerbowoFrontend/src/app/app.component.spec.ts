import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AppComponent } from './app.component';
import { NavComponent } from './shared/components/nav/nav.component';
import { SearchComponent } from './shared/components/search/search.component';
import { MenuComponent } from './shared/components/menu/menu.component';
import { FooterComponent } from './shared/components/footer/footer.component';

@Component({ selector: 'app-nav', template: '' })
class NavStubComponent {}

@Component({ selector: 'app-search', template: '' })
class SearchStubComponent {}

@Component({ selector: 'app-menu', template: '' })
class MenuStubComponent {}

@Component({ selector: 'app-footer', template: '' })
class FooterStubComponent {}

describe('AppComponent', () => {
  let component: AppComponent;
  let fixture: ComponentFixture<AppComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [provideRouter([])]
    })
      .overrideComponent(AppComponent, {
        remove: { imports: [NavComponent, SearchComponent, MenuComponent, FooterComponent] },
        add: { imports: [NavStubComponent, SearchStubComponent, MenuStubComponent, FooterStubComponent] }
      })
      .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the app', () => {
    expect(component).toBeTruthy();
  });
});
