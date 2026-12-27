import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { DataService } from './data.service';

describe('DataService', () => {
  let service: DataService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DataService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should initialize with "puste"', async () => {
    await expect(firstValueFrom(service.cartTotal$)).resolves.toBe('puste');
  });

  it('should emit "puste" when total is 0', async () => {
    service.changeTotalCartProducts(0);

    await expect(firstValueFrom(service.cartTotal$)).resolves.toBe('puste');
  });

  it('should emit number when total is greater than 0', async () => {
    const testValue = 5;

    service.changeTotalCartProducts(testValue);

    await expect(firstValueFrom(service.cartTotal$)).resolves.toBe(testValue);
  });
});
