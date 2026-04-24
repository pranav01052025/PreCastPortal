import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse,
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Router } from '@angular/router';
import { UserService } from '../services/user.service';

@Injectable()
export class TokenInterceptor implements HttpInterceptor {
  isRefreshing: boolean = false;

  constructor(private router: Router, private userService: UserService) {}

  intercept(
    request: HttpRequest<unknown>,
    next: HttpHandler
  ): Observable<HttpEvent<unknown>> {
    const token = localStorage.getItem('token');
    if (token) {
      request = request.clone({
        setHeaders: { Authorization: `bearer ${token}` },
      });
    }
    return next.handle(request).pipe(
      catchError((error) => {
        if (
          error instanceof HttpErrorResponse &&
          !request.url.includes('UserRegister/signin') &&
          !request.url.includes('UserRegister/logout') &&
          error.status === 401
        ) {
          return this.handle401Error(request, next);
        }

        return throwError(() => error);
      })
    );
  }
  private handle401Error(request: HttpRequest<any>, next: HttpHandler) {
    if (!this.isRefreshing) {
      this.isRefreshing = true;
      if (localStorage.getItem('isLoggedIn')) {
        var userdetails = JSON.parse(
          localStorage.getItem('User_data_obj') || '{}'
        );
        var obj = {
          email: userdetails.Email,
        };
        this.userService.Logout(obj).subscribe((res) => {});
        if (!this.router.url.includes('signin')) {
          alert('Your session is expired!!! Please login again.');
        }
        this.router.navigate(['/signin']);
        localStorage.setItem('isLoggedIn', 'false');
        localStorage.setItem('userName', '');
        localStorage.setItem('token', '');
        localStorage.setItem('role', '');
        localStorage.setItem('emails', '');
        localStorage.setItem('User_data_obj', '');
        localStorage.setItem('userId', '');
      }
    }
    return next.handle(request);
  }
}
