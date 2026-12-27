import { HttpInterceptorFn } from '@angular/common/http';
import { environment } from 'src/environments/environment';

const RELATIVE_BASE_URL = 'http://localhost';

export function isAllowedRequest(url: string, apiUrl: string = environment.apiUrl): boolean {
  try {
    const api = new URL(apiUrl, RELATIVE_BASE_URL);
    const request = new URL(url, RELATIVE_BASE_URL);

    if (request.origin !== api.origin) {
      return false;
    }

    const apiPath = api.pathname.endsWith('/') ? api.pathname : `${api.pathname}/`;
    if (!request.pathname.startsWith(apiPath)) {
      return false;
    }

    const authPath = `${apiPath}auth`;
    return request.pathname !== authPath && !request.pathname.startsWith(`${authPath}/`);
  } catch {
    return false;
  }
}

export const jwtInterceptor: HttpInterceptorFn = (req, next) => {
  const token = localStorage.getItem('token');

  if (token && isAllowedRequest(req.url)) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(req);
};
