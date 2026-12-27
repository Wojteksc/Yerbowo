import { HttpErrorResponse, HttpHandlerFn, HttpRequest, HttpResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { errorInterceptor } from './error.interceptor';

describe('errorInterceptor', () => {
  it('should clone the request with credentials and forward it', () => {
    const request = new HttpRequest('GET', '/api/test');
    let forwardedRequest: HttpRequest<unknown> | undefined;
    let status: number | undefined;

    const next: HttpHandlerFn = (req) => {
      forwardedRequest = req;
      return of(new HttpResponse({ status: 200 }));
    };

    errorInterceptor(request, next).subscribe(event => {
      status = (event as HttpResponse<unknown>).status;
    });

    expect(forwardedRequest).not.toBe(request);
    expect(forwardedRequest?.withCredentials).toBe(true);
    expect(status).toBe(200);
  });

  it('should propagate the API error reason', () => {
    let receivedError: unknown;
    const next: HttpHandlerFn = () => throwError(() => new HttpErrorResponse({
      error: { reason: 'Nieprawidłowe dane' },
      status: 400
    }));

    errorInterceptor(new HttpRequest('GET', '/api/test'), next).subscribe({
      error: error => receivedError = error
    });

    expect(receivedError).toBe('Nieprawidłowe dane');
  });

  it('should return a fallback message when the error has no reason', () => {
    let receivedError: unknown;
    const next: HttpHandlerFn = () => throwError(() => new HttpErrorResponse({
      error: {},
      status: 500
    }));

    errorInterceptor(new HttpRequest('GET', '/api/test'), next).subscribe({
      error: error => receivedError = error
    });

    expect(receivedError).toBe('Błąd serwera.');
  });

  it('should return a fallback message when the error body is empty', () => {
    let receivedError: unknown;
    const next: HttpHandlerFn = () => throwError(() => new HttpErrorResponse({
      error: null,
      status: 500
    }));

    errorInterceptor(new HttpRequest('GET', '/api/test'), next).subscribe({
      error: error => receivedError = error
    });

    expect(receivedError).toBe('Błąd serwera.');
  });
});
