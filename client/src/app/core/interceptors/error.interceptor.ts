import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const snackBar = inject(MatSnackBar);
  const authService = inject(AuthService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        if (req.url.includes('/auth/login')) {
          return throwError(() => error);
        }

        snackBar.open('Your session expired. Please log in again.', 'Dismiss', {
          duration: 5000
        });
        authService.logout();
      } else {
        const message = error.error?.message ?? 'Something went wrong. Please try again.';
        snackBar.open(message, 'Dismiss', { duration: 5000 });
      }

      return throwError(() => error);
    })
  );
};
