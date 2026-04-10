import { CanActivateFn, Router } from '@angular/router';
import { CookieService } from 'ngx-cookie-service';
import { AuthService } from '../services/auth.service';
import { inject } from '@angular/core';
import { jwtDecode } from 'jwt-decode';

export const authGuard: CanActivateFn = (route, state) => {
  const cookieService = inject(CookieService);
  const authService = inject(AuthService);
  const router = inject(Router);
  const user = authService.getUser();

  let token = cookieService.get('Authentication');

  if (user && token) {
    token = token.replace('Bearer ', '');

    const decodeToken: any = jwtDecode(token);

    const expirationDate = decodeToken.exp * 1000;
    const currentTime = new Date().getTime();

    if (expirationDate < currentTime) {
      authService.logout();
      window.location.replace('/login');
      return false;
    }

    // Kiểm tra role của người dùng (nếu route yêu cầu role admin)
    const requiredRole = route.data?.['role']; // Lấy role yêu cầu từ route data
    const userRole = decodeToken['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

    if (requiredRole) {
      const userRoleLower = userRole?.toLowerCase();

      const hasAccess =
        Array.isArray(requiredRole)
          ? requiredRole.map(role => role.toLowerCase()).includes(userRoleLower)
          : userRoleLower === requiredRole.toLowerCase();
      if (!hasAccess) {
      console.log('Required Role:', requiredRole);
      console.log('User Role:', userRole);
      window.location.href = `/home`;
      return false;
      }
    }

    return true;
  }

  authService.logout();
  window.location.replace('/login');
  return false;
};
