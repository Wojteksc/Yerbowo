import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { environment } from 'src/environments/environment';
import { isAllowedRequest, jwtInterceptor } from './jwt.interceptor';

describe('jwtInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;

  const apiUrl = (path: string) => `${environment.apiUrl}${path}`;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([jwtInterceptor])),
        provideHttpClientTesting()
      ]
    });
    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should attach Bearer token for allowed API requests', () => {
    localStorage.setItem('token', 'abc');
    const url = apiUrl('products');

    http.get(url).subscribe();
    const req = httpMock.expectOne(url);
    expect(req.request.headers.get('Authorization')).toBe('Bearer abc');
    req.flush({});
  });

  it('should attach Bearer token when the path only contains "auth" as a substring', () => {
    localStorage.setItem('token', 'abc');
    const url = apiUrl('authors');

    http.get(url).subscribe();
    const req = httpMock.expectOne(url);
    expect(req.request.headers.get('Authorization')).toBe('Bearer abc');
    req.flush({});
  });

  it('should not attach Bearer token for auth endpoints', () => {
    localStorage.setItem('token', 'abc');
    const url = apiUrl('auth/login');

    http.post(url, {}).subscribe();
    const req = httpMock.expectOne(url);
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('should not attach Bearer token for external domains or requests outside the API path', () => {
    localStorage.setItem('token', 'abc');

    const externalUrl = 'https://evil.example/?next=http://localhost:5000/api/products';
    http.get(externalUrl).subscribe();
    const externalReq = httpMock.expectOne(externalUrl);
    expect(externalReq.request.headers.has('Authorization')).toBe(false);
    externalReq.flush({});

    const otherPathUrl = 'http://localhost:5000/other';
    http.get(otherPathUrl).subscribe();
    const otherReq = httpMock.expectOne(otherPathUrl);
    expect(otherReq.request.headers.has('Authorization')).toBe(false);
    otherReq.flush({});
  });

  it('should not attach Bearer token when the token is missing', () => {
    const url = apiUrl('products');

    http.get(url).subscribe();
    const req = httpMock.expectOne(url);
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('should allow relative API requests when the configured API URL is relative', () => {
    expect(isAllowedRequest('api/products', 'api/')).toBe(true);
    expect(isAllowedRequest('/api/products', 'api/')).toBe(true);
    expect(isAllowedRequest('api/authors', 'api/')).toBe(true);
    expect(isAllowedRequest('api/auth', 'api/')).toBe(false);
    expect(isAllowedRequest('api/auth/login', 'api/')).toBe(false);
    expect(isAllowedRequest('api/products', 'api')).toBe(true);
    expect(isAllowedRequest('api/auth/login', 'api')).toBe(false);
  });

  it('should reject malformed and mismatched URLs', () => {
    expect(isAllowedRequest('http://[invalid', environment.apiUrl)).toBe(false);
    expect(isAllowedRequest('https://localhost:5000/api/products', environment.apiUrl)).toBe(false);
    expect(isAllowedRequest('api/products', environment.apiUrl)).toBe(false);
  });
});
