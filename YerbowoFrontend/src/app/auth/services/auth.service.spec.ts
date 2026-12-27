import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { AuthService } from './auth.service';
import { environment } from 'src/environments/environment';

function createFakeJwt(payload: Record<string, unknown>): string {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = btoa(JSON.stringify(payload));
  return `${header}.${body}.signature`;
}

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;
  const baseUrl = `${environment.apiUrl}auth/`;

  const fakeJwt = createFakeJwt({
    sub: '1234567890',
    name: 'John Doe',
    iat: 1516239022
  });

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('login', () => {
    it('should store token and photoUrl on successful login', () => {
      const mockResponse = {
        token: { token: fakeJwt },
        photoUrl: 'http://photo.url'
      };

      vi.spyOn(service as any, 'handleAuthResponse');

      service.login({ email: 'test@test.com', password: '123456' }).subscribe(() => {
        expect(localStorage.getItem('token')).toBe(mockResponse.token.token);
        expect(localStorage.getItem('photoUrl')).toBe(mockResponse.photoUrl);
        expect(service['decodedToken']).toBeTruthy();
        expect(service['photoUrl']).toBe(mockResponse.photoUrl);
      });

      const req = httpMock.expectOne(baseUrl + 'login');
      expect(req.request.method).toBe('POST');
      req.flush(mockResponse);
    });

    it('should keep auth state empty when login response has no token or photo', () => {
      service.login({ email: 'test@test.com', password: '123456' }).subscribe();

      const req = httpMock.expectOne(baseUrl + 'login');
      req.flush({});

      expect(localStorage.getItem('token')).toBeNull();
      expect(localStorage.getItem('photoUrl')).toBeNull();
      expect(service.decodedToken).toBeNull();
      expect(service.photoUrl).toBeNull();
    });
  });

  describe('loginWithSocial', () => {
    it('should call correct endpoint and store token/photo', () => {
      const response = { token: { token: fakeJwt }, photoUrl: 'photo-url' };

      service.loginWithSocial({ provider: 'google' }).subscribe(() => {
        expect(localStorage.getItem('token')).toBe(fakeJwt);
        expect(localStorage.getItem('photoUrl')).toBe('photo-url');
      });

      const req = httpMock.expectOne(baseUrl + 'socialLogin');
      expect(req.request.method).toBe('POST');
      req.flush(response);
    });
  });

  describe('signOut', () => {
    it('should clear localStorage and service fields', () => {
      localStorage.setItem('token', 'token');
      localStorage.setItem('photoUrl', 'photoUrl');
      service['decodedToken'] = { name: 'test' };
      service['photoUrl'] = 'photoUrl';

      service.signOut();

      expect(localStorage.getItem('token')).toBeNull();
      expect(localStorage.getItem('photoUrl')).toBeNull();
      expect(service['decodedToken']).toBeNull();
      expect(service['photoUrl']).toBeNull();
    });
  });

  describe('isLoggedIn', () => {
    it('should return false if no token', () => {
      expect(service.isLoggedIn()).toBe(false);
    });

    it('should return false if token is expired', () => {
      const expiredToken = createFakeJwt({
        sub: '123',
        exp: Math.floor(Date.now() / 1000) - 60
      });
      localStorage.setItem('token', expiredToken);
      expect(service.isLoggedIn()).toBe(false);
    });

    it('should return false if token is malformed', () => {
      localStorage.setItem('token', 'malformed-token');
      expect(service.isLoggedIn()).toBe(false);
    });

    it('should return true if token is valid', () => {
      const validToken = createFakeJwt({
        sub: '123',
        exp: Math.floor(Date.now() / 1000) + 3600
      });
      localStorage.setItem('token', validToken);
      expect(service.isLoggedIn()).toBe(true);
    });

    it('should return true if token has no expiration date', () => {
      localStorage.setItem('token', fakeJwt);
      expect(service.isLoggedIn()).toBe(true);
    });
  });

  describe('register', () => {
    it('should post user to register endpoint', () => {
      const user = { email: 'test@test.com', password: '123' };

      service.register(user as any).subscribe(res => {
        expect(res).toEqual({ message: 'ok' });
      });

      const req = httpMock.expectOne(baseUrl + 'register');
      expect(req.request.method).toBe('POST');
      req.flush({ message: 'ok' });
    });
  });

  describe('confirmEmail', () => {
    it('should post email data to confirmEmail endpoint', () => {
      const data = { email: 'a@b.com', token: 'abc' };

      service.confirmEmail(data).subscribe(res => {
        expect(res).toEqual({ confirmed: true });
      });

      const req = httpMock.expectOne(baseUrl + 'confirmEmail');
      expect(req.request.method).toBe('POST');
      req.flush({ confirmed: true });
    });
  });

  describe('restoreSession', () => {
    it('should restore session from localStorage', () => {
      const token = createFakeJwt({ name: 'User' });
      localStorage.setItem('token', token);
      localStorage.setItem('photoUrl', 'http://image.com');

      service.restoreSession();

      expect(service.decodedToken).toEqual(expect.objectContaining({ name: 'User' }));
      expect(service.photoUrl).toEqual('http://image.com');
    });

    it('should restore the session when the service is created', () => {
      localStorage.setItem('token', fakeJwt);
      localStorage.setItem('photoUrl', 'http://image.com');

      const freshService = new AuthService(TestBed.inject(HttpClient));

      expect(freshService.decodedToken).toEqual(expect.objectContaining({ sub: '1234567890' }));
      expect(freshService.photoUrl).toEqual('http://image.com');
    });

    it('should ignore a malformed token when restoring the session', () => {
      localStorage.setItem('token', 'invalid-token');

      expect(() => service.restoreSession()).not.toThrow();
      expect(service.decodedToken).toBeNull();
    });
  });
});
