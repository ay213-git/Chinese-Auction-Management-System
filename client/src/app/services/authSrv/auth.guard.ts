import { Injectable, inject } from '@angular/core';
import { CanActivate, Router, UrlTree, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from './auth-service';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  private auth = inject(AuthService);
  private router = inject(Router);



  canActivate(route?: ActivatedRouteSnapshot): boolean | UrlTree {

  if (!this.auth.isLoggedIn()) {
    return this.router.parseUrl('/login');
  }

  const requiredRole = route?.data?.['role'];

  if (requiredRole) {
    const userRole = this.auth.getRole();

    if (userRole !== requiredRole) {
      return this.router.parseUrl('/gifts');
    }
  }

  return true;
}

  // canActivate(route?: ActivatedRouteSnapshot): boolean | UrlTree {
  //   if (!this.auth.isLoggedIn()) return this.router.parseUrl('/');

  //   const requiredRole = route?.data && (route.data as any).role;
  //   if (requiredRole) {
  //     const userRole = this.auth.getRole();
  //     if (userRole !== requiredRole) return this.router.parseUrl('/');
  //   }

  //   return true;
  // }
}
