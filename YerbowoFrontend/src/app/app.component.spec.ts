import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { AppComponent } from './app.component';

@Component({
  selector: 'app-nav',
  template: ''
})
class NavStubComponent {}

@Component({
  selector: 'app-search',
  template: ''
})
class SearchStubComponent {}

@Component({
  selector: 'app-menu',
  template: ''
})
class MenuStubComponent {}

@Component({
  selector: 'app-footer',
  template: ''
})
class FooterStubComponent {}

describe('AppComponent', () => {
  let component: AppComponent;
  let fixture: ComponentFixture<AppComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [
        AppComponent,
        NavStubComponent,
        SearchStubComponent,
        MenuStubComponent,
        FooterStubComponent
      ],
      imports: [RouterTestingModule]
    }).compileComponents();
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
