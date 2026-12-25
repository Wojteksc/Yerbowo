import { HttpErrorResponse, HttpHandler, HttpRequest, HttpResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { ErrorInterceptor } from './error.interceptor';

describe('ErrorInterceptor', () => {
  let interceptor: ErrorInterceptor;
  let next: jasmine.SpyObj<HttpHandler>;

  beforeEach(() => {
    interceptor = new ErrorInterceptor();
    next = jasmine.createSpyObj('HttpHandler', ['handle']);
  });

  it('should clone the request with credentials and forward it', () => {
    next.handle.and.returnValue(of(new HttpResponse({ status: 200 })));
    const request = new HttpRequest('GET', '/api/test');
    let status: number | undefined;

    interceptor.intercept(request, next).subscribe(event => {
      status = (event as HttpResponse<unknown>).status;
    });

    const forwardedRequest = next.handle.calls.mostRecent().args[0] as HttpRequest<unknown>;
    expect(forwardedRequest).not.toBe(request);
    expect(forwardedRequest.withCredentials).toBeTrue();
    expect(status).toBe(200);
  });

  it('should propagate the API error reason', () => {
    next.handle.and.returnValue(throwError(() => new HttpErrorResponse({
      error: { reason: 'Nieprawidłowe dane' },
      status: 400
    })));
    let receivedError: unknown;

    interceptor.intercept(new HttpRequest('GET', '/api/test'), next).subscribe({
      error: error => receivedError = error
    });

    expect(receivedError).toBe('Nieprawidłowe dane');
  });

  it('should return a fallback message when the error has no reason', () => {
    next.handle.and.returnValue(throwError(() => new HttpErrorResponse({
      error: {},
      status: 500
    })));
    let receivedError: unknown;

    interceptor.intercept(new HttpRequest('GET', '/api/test'), next).subscribe({
      error: error => receivedError = error
    });

    expect(receivedError).toBe('Błąd serwera.');
  });

  it('should return a fallback message when the error body is empty', () => {
    next.handle.and.returnValue(throwError(() => new HttpErrorResponse({
      error: null,
      status: 500
    })));
    let receivedError: unknown;

    interceptor.intercept(new HttpRequest('GET', '/api/test'), next).subscribe({
      error: error => receivedError = error
    });

    expect(receivedError).toBe('Błąd serwera.');
  });
});
